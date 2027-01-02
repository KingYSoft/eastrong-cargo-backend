using Abp.AspNetCore.SignalR.Notifications;
using Abp.IO;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Facade.AspNetCore.Configuration;
using Facade.Core.Configuration;
using SjcEBooking.DomainService.Folders;
using SjcEBooking.Web.Core;
using SjcEBooking.Web.Host.Hubs;
using SjcEBooking.Web.Host.Schedules;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.IO;
using SjcEBooking.DomainService.Share;
using Abp.Quartz;
using Quartz;
using Abp.Timing;
using System;
using Microsoft.Extensions.Hosting;
using Abp.BlobStoring;
using System.Configuration;
using Abp.BlobStoring.FileSystem;
using Abp.BlobStoring.Azure;

namespace SjcEBooking.Web.Host
{
    [DependsOn(
              typeof(SjcEBookingWebCoreModule)
              )]
    public class SjcEBookingWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public SjcEBookingWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.BuildConfiguration(new FacadeConfigurationBuilderOptions()
            {
                UserSecretsAssembly = typeof(SjcEBookingWebHostModule).GetAssembly()
            });
        }
        /// <summary>
        /// 预加载
        /// </summary>
        public override void PreInitialize()
        {
            // set utc
            Clock.Provider = ClockProviders.Utc;

            // set licence
            Facade.Configuration.FacadeCoreConfigurationExtensions.Facade(Configuration.Modules).Configure(options =>
            {
                options.Licence = _appConfiguration["FacadeConfiguration:Licence"];
            });

            Configuration.BackgroundJobs.MaxWaitingJobToProcessPerPeriod = 5;
            Configuration.Caching.ConfigureAll(option =>
            {
                option.DefaultSlidingExpireTime = TimeSpan.FromMinutes(5);
            });
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SjcEBookingWebHostModule).GetAssembly());
            //hub 被继承后，HubconnectionStore 连接数是空
            if (Configuration.Notifications.Notifiers.Contains(typeof(SignalRRealTimeNotifier)))
            {
                Configuration.Notifications.Notifiers.Remove(typeof(SignalRRealTimeNotifier));
            }
            Configuration.Notifications.Notifiers.Add<NewSignalRRealTimeNotifier>();

            // 永久业务文件统一使用默认 Blob Container；SIT 即使运行在 Production Host 环境也必须落本地目录。
            Configuration.Modules.AbpBlobStoring().Containers.ConfigureDefault(options =>
            {
                options.IsMultiTenant = SjcEBookingConsts.MultiTenancyEnabled;
                var appName = _appConfiguration["FacadeConfiguration:AppName"];
                AppBlobProvider provider;
                try
                {
                    provider = AppBlobProviderSelector.Select(_env.EnvironmentName, appName);
                }
                catch (InvalidOperationException exception)
                {
                    throw new ConfigurationErrorsException(exception.Message, exception);
                }

                if (provider == AppBlobProvider.FileSystem)
                {
                    options.UseFileSystem(fileSystem =>
                    {
                        fileSystem.BasePath = Path.Combine(_env.WebRootPath, "blob-files");
                        fileSystem.AppendContainerNameToBasePath = false;
                    });
                }
                else if (provider == AppBlobProvider.Azure)
                {
                    var connectionString = _appConfiguration["FacadeConfiguration:AzureBlobString"];
                    if (string.IsNullOrWhiteSpace(connectionString))
                    {
                        throw new ConfigurationErrorsException("FacadeConfiguration:AzureBlobString is required for UAT and PRD.");
                    }

                    options.UseAzure(azure =>
                    {
                        azure.ConnectionString = connectionString;
                        azure.CreateContainerIfNotExists = true;
                        azure.ContainerName = appName.ToLower();
                    });
                }
            });
        }
        public override void PostInitialize()
        {
            StartQuartz();
            SetAppFolders();
        }
        private void StartQuartz()
        {
            var _config = IocManager.Resolve<IFacadeConfiguration>();
            var _job = IocManager.Resolve<IQuartzScheduleJobManager>();

            _job.ScheduleAsync<SignalRUpdateSystemSchedule>(job =>
            {
                job.WithIdentity("SignalRUpdateSystemSchedule").WithDescription("SignalRUpdateSystemScheduleDescription");
            }, trigger =>
            {
                //5秒之后只执行一次
                trigger.WithIdentity("SignalRUpdateSystemScheduleTrigger").WithDescription("SignalRUpdateSystemScheduleTriggerDescription")
                //.WithSimpleSchedule(a => a.WithRepeatCount(1).WithInterval(System.TimeSpan.FromSeconds(1)));
                .WithCronSchedule("0/5 * * * * ? *")
                .StartNow();
            });

            if (bool.TryParse(_appConfiguration["EmailBookingImport:Enabled"], out var enabled) && enabled)
            {
                var sourceConnection = SjcEBookingConsts.EmailBookingSourceConnectionString;
                _job.ScheduleAsync<EmailBookingSchedule>(job =>
                    job.WithIdentity("EmailBookingSchedule").UsingJobData("SourceConnectionString", sourceConnection),
                    trigger => trigger.WithIdentity("EmailBookingScheduleTrigger")
                        .WithSimpleSchedule(schedule => schedule.WithIntervalInSeconds(60).RepeatForever())
                        .StartNow());
            }

            // _job.ScheduleAsync<DemoSchedule>(job =>
            // {
            //     job.WithIdentity("DemoSchedule").WithDescription("DemoScheduleDescription");
            // }, trigger =>
            // {
            //     //5秒之后只执行一次
            //     trigger.WithIdentity("DemoScheduleTrigger").WithDescription("DemoScheduleTriggerDescription")
            //     //.WithSimpleSchedule(a => a.WithRepeatCount(1).WithInterval(System.TimeSpan.FromSeconds(1)));
            //     .WithCronSchedule("0/5 * * * * ? *")
            //     .StartNow();
            // });
        }
        private void SetAppFolders()
        {
            var appFolders = IocManager.Resolve<AppFolders>();


            appFolders.FileUploadFolder = Path.Combine(_env.WebRootPath, "files", "uploads");
            appFolders.TempFileUploadFolder = Path.Combine(_env.WebRootPath, "temps", "uploads");
            appFolders.TempFileDownloadFolder = Path.Combine(_env.WebRootPath, "temps", "downloads");

            appFolders.FilePdfFolder = Path.Combine(_env.WebRootPath, "files", "pdf");
            appFolders.FilePdfUrl = "/files/pdf";
            appFolders.FileEDocFolder = Path.Combine(_env.WebRootPath, "files", "edoc");
            appFolders.FileEDocUrl = "/files/edoc";
            appFolders.WebRootPath = _env.WebRootPath;
            if (_env.IsDevelopment() || _env.EnvironmentName.Equals("Test", StringComparison.OrdinalIgnoreCase))
            {
                appFolders.SunDir = Path.Combine("c:\\", "sun");
            }
            else
            {
                appFolders.SunDir = Path.Combine(_env.WebRootPath, "sun");
            }

            try
            {
                DirectoryHelper.CreateIfNotExists(appFolders.FileUploadFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.TempFileUploadFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.TempFileDownloadFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.FilePdfFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.FileEDocFolder);
                DirectoryHelper.CreateIfNotExists(appFolders.WebRootPath);
            }
            catch { }
        }
    }
}

