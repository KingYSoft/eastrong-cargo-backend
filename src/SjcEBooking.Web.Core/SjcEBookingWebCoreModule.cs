using Abp.Dependency;
using Abp.Localization;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Facade.AspNetCore;
using Facade.AspNetCore.Configuration;
// using Facade.AspNetCore.Zero;
using Facade.Core.Configuration;
using SjcEBooking.Application;
using SjcEBooking.DomainService.Share;
using SjcEBooking.Web.Core.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

namespace SjcEBooking.Web.Core
{
    [DependsOn(
                typeof(SjcEBookingApplicationModule),
                typeof(FacadeAspNetCoreModule)
                // typeof(FacadeAspNetCoreZeroModule)
                )]
    public class SjcEBookingWebCoreModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public SjcEBookingWebCoreModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.BuildConfiguration(new FacadeConfigurationBuilderOptions()
            {
                UserSecretsAssembly = typeof(SjcEBookingWebCoreModule).GetAssembly()
            });
        }

        public override void PreInitialize()
        {
            IocManager.RegisterIfNot<IFacadeConfiguration, FacadeConfiguration>(Abp.Dependency.DependencyLifeStyle.Singleton);
            var facadeConfiguration = IocManager.Resolve<FacadeConfiguration>();
            _appConfiguration.GetSection("FacadeConfiguration").Bind(facadeConfiguration);
            facadeConfiguration.AppRootPath = _env.ContentRootPath;
            facadeConfiguration.IsDevelopment = _env.EnvironmentName.Equals("Development", StringComparison.OrdinalIgnoreCase);
            facadeConfiguration.AppEnvName = _env.EnvironmentName;
            facadeConfiguration.SqlServerConnString = SjcEBookingConsts.DefaultConnectionString;
            facadeConfiguration.MySqlConnString = _appConfiguration.GetConnectionString(SjcEBookingConsts.MySqlConnectionStringName);

            Configuration.Auditing.IsEnabled = true;
            Configuration.Auditing.IsEnabledForAnonymousUsers = true;
            Configuration.Auditing.SaveReturnValues = true;
            Configuration.BackgroundJobs.IsJobExecutionEnabled = true;
            Configuration.MultiTenancy.IsEnabled = SjcEBookingConsts.MultiTenancyEnabled;
            Configuration.DefaultNameOrConnectionString = SjcEBookingConsts.DefaultConnectionString;
            Configuration.UnitOfWork.Timeout = new TimeSpan(0, 0, 30);

            Configuration.Localization.Languages.Clear();
            Configuration.Localization.Languages.Add(new LanguageInfo("en", "English", isDefault: true));
            Configuration.Localization.Languages.Add(new LanguageInfo("zh-Hans", "中文简体"));
            Configuration.Localization.Languages.Add(new LanguageInfo("zh-Hant", "中文繁體"));
            Configuration.Localization.Languages.Add(new LanguageInfo("vi", "Tiếng Việt"));
            ConfigureTokenAuth();

        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(SjcEBookingWebCoreModule).GetAssembly());
        }

        public override void PostInitialize()
        {
        }

        public override void Shutdown()
        {
        }

        private void ConfigureTokenAuth()
        {
            IocManager.RegisterIfNot<TokenAuthConfiguration>();
            var tokenAuthConfig = IocManager.Resolve<TokenAuthConfiguration>();

            tokenAuthConfig.SecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_appConfiguration["Authentication:JwtBearer:SecurityKey"]));
            tokenAuthConfig.Issuer = _appConfiguration["Authentication:JwtBearer:Issuer"];
            tokenAuthConfig.Audience = _appConfiguration["Authentication:JwtBearer:Audience"];
            tokenAuthConfig.SigningCredentials = new SigningCredentials(tokenAuthConfig.SecurityKey, SecurityAlgorithms.HmacSha256);
            tokenAuthConfig.Expiration = TimeSpan.FromDays(1);
            tokenAuthConfig.RefreshTokenExpiration = TimeSpan.FromDays(7);

        }

    }
}
