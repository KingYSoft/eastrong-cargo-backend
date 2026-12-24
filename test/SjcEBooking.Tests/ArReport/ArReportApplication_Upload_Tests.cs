using Abp.Domain.Uow;
using MockQueryable.Moq;
using Moq;
using OfficeOpenXml;
using Shouldly;
using SjcEBooking.Application.ArReport;
using SjcEBooking.Application.ArReport.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.ArReport
{
    public class ArReportApplication_Upload_Tests
    {
        private readonly Mock<IRepositoryService> _mockRepoService;
        private readonly Mock<ISessionManager> _mockSessionManager;

        public ArReportApplication_Upload_Tests()
        {
            _mockRepoService = new Mock<IRepositoryService>();
            _mockSessionManager = new Mock<ISessionManager>();

            _mockSessionManager
                .Setup(x => x.UserSession())
                .ReturnsAsync(new UserSessionInfoDto
                {
                    full_name = "testuser",
                    login_name = "testuser",
                    org_header_pk = "org-pk-001"
                });

            // Mock all repositories used in SaveImportDataAsync
            var mockArImportLogRepo = new Mock<IArImportLogRepository>();
            mockArImportLogRepo.Setup(x => x.InsertAsync(It.IsAny<AR_IMPORT_LOG>()))
                .ReturnsAsync(new AR_IMPORT_LOG());
            mockArImportLogRepo.Setup(x => x.GetAllReadonly())
                .Returns(new List<AR_IMPORT_LOG>().BuildMock());
            mockArImportLogRepo.Setup(x => x.GetAll())
                .Returns(new List<AR_IMPORT_LOG>().BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockArImportLogRepo.Object);

            var mockArProfileRepo = new Mock<IArProfileRepository>();
            mockArProfileRepo.Setup(x => x.InsertAsync(It.IsAny<AR_PROFILE>()))
                .ReturnsAsync(new AR_PROFILE());
            mockArProfileRepo.Setup(x => x.GetAll())
                .Returns(new List<AR_PROFILE>().BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockArProfileRepo.Object);

            var mockSoaRecordRepo = new Mock<ISoaRecordRepository>();
            mockSoaRecordRepo.Setup(x => x.InsertAsync(It.IsAny<SOA_RECORD>()))
                .ReturnsAsync(new SOA_RECORD());
            mockSoaRecordRepo.Setup(x => x.GetAll())
                .Returns(new List<SOA_RECORD>().BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockSoaRecordRepo.Object);

            var mockArAgingRepo = new Mock<IArAgingSummaryRepository>();
            mockArAgingRepo.Setup(x => x.InsertAsync(It.IsAny<AR_AGING_SUMMARY>()))
                .ReturnsAsync(new AR_AGING_SUMMARY());
            mockArAgingRepo.Setup(x => x.GetAll())
                .Returns(new List<AR_AGING_SUMMARY>().BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockArAgingRepo.Object);

            var mockNetArApRepo = new Mock<INetArApMatchingRepository>();
            mockNetArApRepo.Setup(x => x.InsertAsync(It.IsAny<NET_AR_AP_MATCHING>()))
                .ReturnsAsync(new NET_AR_AP_MATCHING());
            mockNetArApRepo.Setup(x => x.GetAll())
                .Returns(new List<NET_AR_AP_MATCHING>().BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockNetArApRepo.Object);
        }

        private ArReportApplication CreateApplication()
        {
            var app = new ArReportApplication(_mockRepoService.Object, _mockSessionManager.Object);

            // ABP ApplicationService 的 UnitOfWorkManager 通过属性注入，
            // 单元测试中需手动设置，否则 CurrentUnitOfWork.SaveChangesAsync() 会抛异常
            var mockUowManager = new Mock<IUnitOfWorkManager>();
            var mockActiveUow = new Mock<IActiveUnitOfWork>();
            mockActiveUow.Setup(x => x.SaveChangesAsync())
                .Returns(Task.CompletedTask);
            mockUowManager.SetupGet(x => x.Current).Returns(mockActiveUow.Object);
            app.UnitOfWorkManager = mockUowManager.Object;

            return app;
        }

        private static byte[] CreateMainDetailsExcel()
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Main Details");
            ws.Cells[1, 2].Value = "Eastrong International Logistics Co., Ltd. (HA2)";
            ws.Cells[2, 2].Value = "Organization AR Profile Report - Main Details";
            ws.Cells[5, 2].Value = "Debtor/Receivables:EASINTHKG";
            ws.Cells[8, 2].Value = "Local Currency: CNY";

            ws.Cells[10, 2].Value = "Organization ";
            ws.Cells[10, 3].Value = "Name ";
            ws.Cells[10, 4].Value = "UNLOCO ";
            ws.Cells[10, 9].Value = "Cur ";
            ws.Cells[10, 22].Value = "Std. Terms ";

            ws.Cells[11, 2].Value = "EASINTHKG";
            ws.Cells[11, 3].Value = "EASTRONG INTERNATIONAL LOGISTICS CO., LIMITED";
            ws.Cells[11, 4].Value = "HKHKG";
            ws.Cells[11, 9].Value = "USD";
            ws.Cells[11, 22].Value = "COD";

            var configWs = package.Workbook.Worksheets.Add("Charge Grouping Roll Up Setting");
            configWs.Cells[1, 1].Value = "#config";

            return package.GetAsByteArray();
        }

        private static byte[] CreateSoaExcel()
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Statement of Account");
            ws.Cells[4, 3].Value = "STATEMENT OF ACCOUNT";
            ws.Cells[5, 5].Value = "EASTRONG INTERNATIONAL LOGISTICS CO., LIMITED";
            ws.Cells[5, 20].Value = "EASINTHKG";
            ws.Cells[6, 20].Value = "CNY";
            ws.Cells[7, 20].Value = "1 of 3";
            ws.Cells[9, 20].Value = "Cash on Delivery";

            ws.Cells[13, 2].Value = "TRANSACTION";
            ws.Cells[13, 7].Value = "DATE";
            ws.Cells[13, 9].Value = "DESCRIPTION";
            ws.Cells[13, 15].Value = "DUE DATE";
            ws.Cells[13, 17].Value = "INV. AMT";
            ws.Cells[13, 20].Value = "BALANCE";
            ws.Cells[13, 23].Value = "TOTAL";

            ws.Cells[14, 2].Value = "INV";
            ws.Cells[14, 3].Value = "SSHA0324613";
            ws.Cells[14, 17].Value = 92637.48;
            ws.Cells[14, 20].Value = 92637.48;
            ws.Cells[14, 23].Value = 92637.48;

            ws.Cells[126, 2].Value = "Bank";
            ws.Cells[126, 9].Value = "SWIFT:";
            ws.Cells[126, 10].Value = "BKCHCNBJ300";
            ws.Cells[127, 2].Value = "Account";
            ws.Cells[127, 5].Value = "446859251712";
            ws.Cells[128, 2].Value = "中国银行九江路支行";
            ws.Cells[130, 2].Value = "Pay Ref";
            ws.Cells[130, 5].Value = "EASINTHKG";
            ws.Cells[131, 2].Value = "Due";
            ws.Cells[131, 5].Value = "CNY";
            ws.Cells[131, 6].Value = "142,362,820.43";

            return package.GetAsByteArray();
        }

        private static byte[] CreateOutstandingArExcel()
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Outstanding AR in Invoice Curre");
            ws.Cells[1, 2].Value = "Eastrong International Logistics Co., Ltd. (HA2)";
            ws.Cells[2, 2].Value = "Receivables Outstanding Transactions - Detail in Invoice Currency as at 202610";
            ws.Cells[3, 2].Value = "Aged by Invoice Date, Period";
            ws.Cells[19, 2].Value = "Local Currency: CNY";

            ws.Cells[20, 2].Value = "Date";
            ws.Cells[20, 3].Value = "Brn.";
            ws.Cells[20, 5].Value = "Type";
            ws.Cells[20, 6].Value = "Transaction Number";
            ws.Cells[20, 11].Value = "Account";
            ws.Cells[20, 13].Value = "Invoiced";
            ws.Cells[20, 14].Value = "Cur";
            ws.Cells[20, 17].Value = "Currency";

            ws.Cells[21, 2].Value = "12865 - HUNAN DONGYI ELECTRICAL SHARE CO.,LTD";

            ws.Cells[23, 2].Value = new DateTime(2025, 12, 30);
            ws.Cells[23, 3].Value = "SHA";
            ws.Cells[23, 5].Value = "INV";
            ws.Cells[23, 6].Value = "2512006590";
            ws.Cells[23, 11].Value = "12865";
            ws.Cells[23, 13].Value = 7300;
            ws.Cells[23, 14].Value = "CNY";
            ws.Cells[23, 17].Value = 7300;

            var filterWs = package.Workbook.Worksheets.Add("Filter");
            filterWs.Cells[1, 1].Value = "Period";

            return package.GetAsByteArray();
        }

        private static byte[] CreateNetArApExcel()
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Net AR&AP Outstanding Transacti");
            ws.Cells[1, 2].Value = "Eastrong International Logistics Co., Ltd. (HA2)";
            ws.Cells[2, 2].Value = "Net - Outstanding AR and AP Transaction Listing Report as at 202601";
            ws.Cells[19, 2].Value = "Local Currency: CNY";

            ws.Cells[21, 3].Value = "ETD";
            ws.Cells[21, 4].Value = "Invoice";
            ws.Cells[21, 5].Value = "Account";
            ws.Cells[21, 6].Value = "Lgr.";
            ws.Cells[21, 7].Value = "Type";
            ws.Cells[21, 8].Value = "Transaction #";
            ws.Cells[21, 9].Value = "Cur";
            ws.Cells[21, 10].Value = "Invoice Total";
            ws.Cells[21, 13].Value = "Job Number";

            ws.Cells[22, 2].Value = "ACCOUNT - 10000FOS 10000";

            ws.Cells[23, 5].Value = "10000FOS";
            ws.Cells[23, 6].Value = "AP";
            ws.Cells[23, 7].Value = "INV";
            ws.Cells[23, 8].Value = "S00278817C";
            ws.Cells[23, 9].Value = "CNY";
            ws.Cells[23, 10].Value = -264;
            ws.Cells[23, 13].Value = "S00278817";

            ws.Cells[24, 5].Value = "10000FOS";
            ws.Cells[24, 6].Value = "AR";
            ws.Cells[24, 7].Value = "INV";
            ws.Cells[24, 8].Value = "2511005144";
            ws.Cells[24, 9].Value = "CNY";
            ws.Cells[24, 10].Value = 52933.18;
            ws.Cells[24, 13].Value = "S00275901";

            return package.GetAsByteArray();
        }

        [Fact]
        public void MaxFiles_Should_Be_4()
        {
            ArReportApplication.MaxFiles.ShouldBe(4);
        }

        [Fact]
        public async Task UploadAndRecognize_With_Empty_File_Content_Should_Return_Error()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput { file_name = "test.xlsx", file_content = Array.Empty<byte>() }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(1);
            result.unrecognized_files.ShouldBe(1);
            result.results[0].is_recognized.ShouldBeFalse();
            result.results[0].error_message.ShouldContain("empty");
        }

        [Fact]
        public async Task UploadAndRecognize_With_Main_Details_File_Should_Recognize()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(1);
            result.results[0].is_recognized.ShouldBeTrue();
            result.results[0].report_type.ShouldBe("main_details");
            result.results[0].target_table.ShouldBe("ar_profile");
        }

        [Fact]
        public async Task UploadAndRecognize_With_SOA_File_Should_Recognize()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Statement of Account.xlsx",
                    file_content = CreateSoaExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(1);
            result.results[0].is_recognized.ShouldBeTrue();
            result.results[0].report_type.ShouldBe("statement_of_account");
            result.results[0].target_table.ShouldBe("soa_record");
        }

        [Fact]
        public async Task UploadAndRecognize_With_Outstanding_AR_File_Should_Recognize()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Outstanding AR in Invoice Currency.xlsx",
                    file_content = CreateOutstandingArExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(1);
            result.results[0].is_recognized.ShouldBeTrue();
            result.results[0].report_type.ShouldBe("outstanding_ar");
            result.results[0].target_table.ShouldBe("ar_aging_summary");
        }

        [Fact]
        public async Task UploadAndRecognize_With_Net_AR_AP_File_Should_Recognize()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Net AR&AP Outstanding Transactions.xlsx",
                    file_content = CreateNetArApExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(1);
            result.results[0].is_recognized.ShouldBeTrue();
            result.results[0].report_type.ShouldBe("net_ar_ap");
            result.results[0].target_table.ShouldBe("net_ar_ap_matching");
        }

        [Fact]
        public async Task UploadAndRecognize_With_Unknown_File_Should_Not_Recognize()
        {
            var app = CreateApplication();
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Sheet1");
            ws.Cells[1, 1].Value = "Unknown Data";
            var unknownBytes = package.GetAsByteArray();

            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "unknown_report.xlsx",
                    file_content = unknownBytes
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(1);
            result.results[0].is_recognized.ShouldBeFalse();
            result.results[0].report_type.ShouldBe("unknown");
        }

        [Fact]
        public async Task UploadAndRecognize_With_Duplicate_Types_Should_Flag_Duplicate()
        {
            var app = CreateApplication();
            var mainDetailsBytes = CreateMainDetailsExcel();

            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details v1.xlsx",
                    file_content = mainDetailsBytes
                },
                new ArReportFileInput
                {
                    file_name = "Main Details v2.xlsx",
                    file_content = mainDetailsBytes
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.has_duplicate.ShouldBeTrue();
            result.duplicate_message.ShouldContain("main_details");
            result.results[0].is_duplicate.ShouldBeTrue();
            result.results[1].is_duplicate.ShouldBeTrue();
        }

        [Fact]
        public async Task UploadAndRecognize_Should_Set_Import_Year_And_Week()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 5);

            result.import_year.ShouldBe(2026);
            result.import_week.ShouldBe(5);
            result.import_batch_no.ShouldStartWith("AR-2026-W05-");
        }

        [Fact]
        public async Task UploadAndRecognize_Should_Calculate_Week_Start_And_End_Date()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.week_start_date.ShouldBe(new DateTime(2025, 12, 29));
            result.week_end_date.ShouldBe(new DateTime(2026, 1, 4));
        }

        [Fact]
        public async Task UploadAndRecognize_With_All_Four_Types_Should_Recognize_All()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                },
                new ArReportFileInput
                {
                    file_name = "Statement of Account.xlsx",
                    file_content = CreateSoaExcel()
                },
                new ArReportFileInput
                {
                    file_name = "Outstanding AR in Invoice Currency.xlsx",
                    file_content = CreateOutstandingArExcel()
                },
                new ArReportFileInput
                {
                    file_name = "Net AR&AP Outstanding Transactions.xlsx",
                    file_content = CreateNetArApExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            result.total_files.ShouldBe(4);
            result.recognized_files.ShouldBe(4);
            result.unrecognized_files.ShouldBe(0);
            result.has_duplicate.ShouldBeFalse();
        }

        [Fact]
        public async Task UploadAndRecognize_Main_Details_Should_Extract_Summary()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var summary = result.results[0].summary;
            summary.ShouldNotBeNull();
            summary.account_code.ShouldBe("EASINTHKG");
            summary.currency.ShouldBe("USD");
            summary.std_terms.ShouldBe("COD");
        }

        [Fact]
        public async Task UploadAndRecognize_SOA_Should_Extract_Bank_Info()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Statement of Account.xlsx",
                    file_content = CreateSoaExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var summary = result.results[0].summary;
            summary.ShouldNotBeNull();
            summary.account_code.ShouldBe("EASINTHKG");
            summary.bank_swift.ShouldBe("BKCHCNBJ300");
            summary.bank_account.ShouldBe("446859251712");
            summary.pay_ref.ShouldBe("EASINTHKG");
        }

        [Fact]

        public async Task UploadAndRecognize_Net_AR_AP_Should_Count_AR_And_AP()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Net AR&AP Outstanding Transactions.xlsx",
                    file_content = CreateNetArApExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var summary = result.results[0].summary;
            summary.ShouldNotBeNull();
            summary.ar_count.ShouldBe(1);
            summary.ap_count.ShouldBe(1);
        }

        [Fact]
        public async Task UploadAndRecognize_Outstanding_AR_Should_Extract_Local_Currency()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Outstanding AR in Invoice Currency.xlsx",
                    file_content = CreateOutstandingArExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var summary = result.results[0].summary;
            summary.ShouldNotBeNull();
            summary.local_currency.ShouldBe("CNY");
        }

        [Fact]
        public async Task UploadAndRecognize_Should_Generate_Batch_No_With_Year_Week()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 10);

            result.import_batch_no.ShouldStartWith("AR-2026-W10-");
        }

        [Fact]
        public async Task UploadAndRecognize_Config_Sheets_Should_Be_Identified()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var sheets = result.results[0].sheets;
            sheets.ShouldNotBeEmpty();
            var configSheet = sheets.FirstOrDefault(s => s.is_config_sheet);
            configSheet.ShouldNotBeNull();
            configSheet.sheet_name.ShouldBe("Charge Grouping Roll Up Setting");
        }

        [Fact]
        public async Task UploadAndRecognize_Main_Details_Should_Have_Column_Headers()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var dataSheet = result.results[0].sheets
                .FirstOrDefault(s => !s.is_config_sheet && s.sheet_name == "Main Details");
            dataSheet.ShouldNotBeNull();
            dataSheet.column_headers.ShouldNotBeEmpty();
            dataSheet.column_headers.Values.ShouldContain("Organization ");
            dataSheet.column_headers.Values.ShouldContain("Name ");
            dataSheet.column_headers.Values.ShouldContain("Cur ");
            dataSheet.column_headers.Values.ShouldContain("Std. Terms ");
        }

        [Fact]
        public async Task UploadAndRecognize_Main_Details_Should_Have_Full_Data()
        {
            var app = CreateApplication();
            var files = new List<ArReportFileInput>
            {
                new ArReportFileInput
                {
                    file_name = "Main Details.xlsx",
                    file_content = CreateMainDetailsExcel()
                }
            };

            var result = await app.UploadAndRecognize(files, null, 2026, 1);

            var dataSheet = result.results[0].sheets
                .FirstOrDefault(s => !s.is_config_sheet && s.sheet_name == "Main Details");
            dataSheet.ShouldNotBeNull();
            dataSheet.full_data.Count.ShouldBeGreaterThan(0);
            dataSheet.non_empty_row_count.ShouldBeGreaterThan(0);
        }
    }
}