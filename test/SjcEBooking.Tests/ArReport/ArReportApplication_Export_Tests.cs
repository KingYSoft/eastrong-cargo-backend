using Moq;
using MockQueryable.Moq;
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
    public class ArReportApplication_Export_Tests
    {
        private readonly Mock<IRepositoryService> _mockRepoService;
        private readonly Mock<ISessionManager> _mockSessionManager;

        public ArReportApplication_Export_Tests()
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
        }

        private ArReportApplication CreateApplication()
        {
            return new ArReportApplication(_mockRepoService.Object, _mockSessionManager.Object);
        }

        private static List<AR_IMPORT_LOG> CreateImportLogTestData()
        {
            return new List<AR_IMPORT_LOG>
            {
                new AR_IMPORT_LOG
                {
                    Id = 1,
                    pk = "log-pk-1",
                    import_batch_no = "AR-2026-W01-20260101000000",
                    import_year = 2026,
                    import_week = 1,
                    upload_date = new DateTime(2026, 1, 1),
                    main_details_rows = 10,
                    statement_rows = 5,
                    outstanding_ar_rows = 100,
                    net_ar_ap_rows = 50,
                    detail_rows = 165,
                    operator_name = "admin",
                    import_status = "imported",
                    is_active = 1,
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 1)
                },
                new AR_IMPORT_LOG
                {
                    Id = 2,
                    pk = "log-pk-2",
                    import_batch_no = "AR-2026-W02-20260108000000",
                    import_year = 2026,
                    import_week = 2,
                    upload_date = new DateTime(2026, 1, 8),
                    main_details_rows = 10,
                    statement_rows = null,
                    outstanding_ar_rows = 80,
                    net_ar_ap_rows = null,
                    detail_rows = 90,
                    operator_name = "admin",
                    import_status = "imported",
                    is_active = 1,
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 8)
                },
                new AR_IMPORT_LOG
                {
                    Id = 3,
                    pk = "log-pk-3",
                    import_batch_no = "AR-2025-W50-20251210000000",
                    import_year = 2025,
                    import_week = 50,
                    upload_date = new DateTime(2025, 12, 10),
                    main_details_rows = null,
                    statement_rows = 3,
                    outstanding_ar_rows = null,
                    net_ar_ap_rows = null,
                    detail_rows = 3,
                    operator_name = "user2",
                    import_status = "failed",
                    error_message = "Excel parse error",
                    is_active = 1,
                    create_user = "user2",
                    CreationTime = new DateTime(2025, 12, 10)
                }
            };
        }

        private static List<AR_PROFILE> CreateArProfileTestData()
        {
            return new List<AR_PROFILE>
            {
                new AR_PROFILE
                {
                    Id = 1,
                    pk = "profile-pk-1",
                    org_detail = "EASINTHKG",
                    org_header = "org-pk-001",
                    arp_unloco = "HKHKG",
                    arp_account_group = "OVA",
                    arp_std_terms = "COD",
                    arp_credit_approved = "Y",
                    arp_credit_on_hold = "N",
                    is_active = 1,
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 1)
                },
                new AR_PROFILE
                {
                    Id = 2,
                    pk = "profile-pk-2",
                    org_detail = "EASINTSHA",
                    org_header = "org-pk-002",
                    arp_unloco = "CNSHA",
                    arp_account_group = "OVB",
                    arp_std_terms = "30D",
                    arp_credit_approved = "N",
                    arp_credit_on_hold = "Y",
                    is_active = 1,
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 2)
                }
            };
        }

        private static List<SOA_RECORD> CreateSoaRecordTestData()
        {
            return new List<SOA_RECORD>
            {
                new SOA_RECORD
                {
                    Id = 1,
                    pk = "soa-pk-1",
                    org_detail = "EASINTHKG",
                    org_header = "org-pk-001",
                    soa_account = "EASINTHKG",
                    soa_currency = "CNY",
                    soa_total_balance = 142362820.43m,
                    soa_overdue_amount = 141574767.68m,
                    soa_bank_swift = "BKCHCNBJ300",
                    soa_bank_account = "446859251712",
                    soa_status = "imported",
                    sys_company = "org-pk-001",
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 1)
                },
                new SOA_RECORD
                {
                    Id = 2,
                    pk = "soa-pk-2",
                    org_detail = "EASINTSHA",
                    org_header = "org-pk-002",
                    soa_account = "EASINTSHA",
                    soa_currency = "USD",
                    soa_total_balance = 50000m,
                    soa_status = "imported",
                    sys_company = "org-pk-002",
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 2)
                }
            };
        }

        private static List<AR_AGING_SUMMARY> CreateArAgingSummaryTestData()
        {
            return new List<AR_AGING_SUMMARY>
            {
                new AR_AGING_SUMMARY
                {
                    Id = 1,
                    pk = "aging-pk-1",
                    org_detail = "org-pk-001",
                    aas_account_code = "12865",
                    aas_invoice_currency = "CNY",
                    aas_local_currency = "CNY",
                    aas_aging_method = "period",
                    aas_period = "202610",
                    aas_invoice_amount = 7300m,
                    aas_current_inv = 7300m,
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 1)
                },
                new AR_AGING_SUMMARY
                {
                    Id = 2,
                    pk = "aging-pk-2",
                    org_detail = "org-pk-002",
                    aas_account_code = "10000FOS",
                    aas_invoice_currency = "USD",
                    aas_local_currency = "CNY",
                    aas_aging_method = "period",
                    aas_period = "202609",
                    aas_invoice_amount = 5000m,
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 2)
                }
            };
        }

        private static List<NET_AR_AP_MATCHING> CreateNetArApTestData()
        {
            return new List<NET_AR_AP_MATCHING>
            {
                new NET_AR_AP_MATCHING
                {
                    Id = 1,
                    pk = "net-pk-1",
                    nam_ar_account = "10000FOS",
                    nam_ap_account = null,
                    nam_currency = "CNY",
                    nam_ar_invoice_amount = 52933.18m,
                    nam_match_status = "imported",
                    nam_job_number = "S00275901",
                    sys_company = "org-pk-001",
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 1)
                },
                new NET_AR_AP_MATCHING
                {
                    Id = 2,
                    pk = "net-pk-2",
                    nam_ar_account = null,
                    nam_ap_account = "10000FOS",
                    nam_currency = "CNY",
                    nam_ap_invoice_amount = 264m,
                    nam_match_status = "imported",
                    nam_job_number = "S00278817",
                    sys_company = "org-pk-001",
                    create_user = "admin",
                    CreationTime = new DateTime(2026, 1, 1)
                }
            };
        }

        /// <summary>
        /// 用 EPPlus 从导出的 byte[] 读取 Excel 包，验证返回的是合法 Excel 文件
        /// </summary>
        private static ExcelPackage ReadExcelPackage(byte[] bytes)
        {
            return new ExcelPackage(new MemoryStream(bytes));
        }

        // ========== ExportImportLog 测试 ==========

        [Fact]
        public async Task ExportImportLog_Should_Return_Valid_Excel_Bytes()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput());

            bytes.ShouldNotBeNull();
            bytes.Length.ShouldBeGreaterThan(0);

            using var package = ReadExcelPackage(bytes);
            package.Workbook.Worksheets.Count.ShouldBe(1);
            var ws = package.Workbook.Worksheets[0];
            ws.Name.ShouldBe("Import Log");
        }

        [Fact]
        public async Task ExportImportLog_Should_Export_All_Records_When_No_Filter()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 表头1行 + 3条数据
            ws.Dimension.Rows.ShouldBe(4);
        }

        [Fact]
        public async Task ExportImportLog_Should_Filter_By_Year()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput
            {
                import_year = 2026
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 表头1行 + 2条2026年数据
            ws.Dimension.Rows.ShouldBe(3);
        }

        [Fact]
        public async Task ExportImportLog_Should_Filter_By_Status()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput
            {
                import_status = "failed"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 表头1行 + 1条failed数据
            ws.Dimension.Rows.ShouldBe(2);
        }

        [Fact]
        public async Task ExportImportLog_Should_Have_Correct_Headers()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Cells[1, 1].Value.ShouldBe("Batch No");
            ws.Cells[1, 2].Value.ShouldBe("Year");
            ws.Cells[1, 3].Value.ShouldBe("Week");
            ws.Cells[1, 4].Value.ShouldBe("Upload Date");
            ws.Cells[1, 11].Value.ShouldBe("Status");
        }

        [Fact]
        public async Task ExportImportLog_Should_Contain_Data_Values()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 第一条数据（按 upload_date 降序，应为 Id=2 的记录）
            ws.Cells[2, 1].Value.ShouldBe("AR-2026-W02-20260108000000");
            ws.Cells[2, 2].Value.ShouldBe(2026);
            ws.Cells[2, 3].Value.ShouldBe(2);
            ws.Cells[2, 11].Value.ShouldBe("imported");
        }

        [Fact]
        public async Task ExportImportLog_Should_Return_Empty_Excel_When_No_Data()
        {
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(new List<AR_IMPORT_LOG>().BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportImportLog(new ArImportLogQueryInput());

            bytes.ShouldNotBeNull();
            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 只有表头行
            ws.Dimension.Rows.ShouldBe(1);
        }

        // ========== ExportArProfile 测试 ==========

        [Fact]
        public async Task ExportArProfile_Should_Return_Valid_Excel_Bytes()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArProfile(new ArProfileQueryInput());

            bytes.ShouldNotBeNull();
            bytes.Length.ShouldBeGreaterThan(0);

            using var package = ReadExcelPackage(bytes);
            package.Workbook.Worksheets.Count.ShouldBe(1);
            var ws = package.Workbook.Worksheets[0];
            ws.Name.ShouldBe("AR Profile");
        }

        [Fact]
        public async Task ExportArProfile_Should_Export_All_Records_When_No_Filter()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArProfile(new ArProfileQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(3); // 表头 + 2条数据
        }

        [Fact]
        public async Task ExportArProfile_Should_Filter_By_Credit_Approved()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArProfile(new ArProfileQueryInput
            {
                arp_credit_approved = "Y"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(2); // 表头 + 1条数据
        }

        [Fact]
        public async Task ExportArProfile_Should_Have_Correct_Headers()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArProfile(new ArProfileQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Cells[1, 1].Value.ShouldBe("Org Detail");
            ws.Cells[1, 2].Value.ShouldBe("UN/Loco");
            ws.Cells[1, 11].Value.ShouldBe("Credit Approved");
            ws.Cells[1, 12].Value.ShouldBe("Credit On Hold");
        }

        [Fact]
        public async Task ExportArProfile_Should_Contain_Data_Values()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArProfile(new ArProfileQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 按 Id 降序，第一条应为 Id=2
            ws.Cells[2, 1].Value.ShouldBe("EASINTSHA");
            ws.Cells[2, 11].Value.ShouldBe("N");
            ws.Cells[2, 12].Value.ShouldBe("Y");
        }

        // ========== ExportSoaRecord 测试 ==========

        [Fact]
        public async Task ExportSoaRecord_Should_Return_Valid_Excel_Bytes()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportSoaRecord(new SoaRecordQueryInput());

            bytes.ShouldNotBeNull();
            bytes.Length.ShouldBeGreaterThan(0);

            using var package = ReadExcelPackage(bytes);
            package.Workbook.Worksheets.Count.ShouldBe(1);
            var ws = package.Workbook.Worksheets[0];
            ws.Name.ShouldBe("SOA Record");
        }

        [Fact]
        public async Task ExportSoaRecord_Should_Export_All_Records_When_No_Filter()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportSoaRecord(new SoaRecordQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(3); // 表头 + 2条数据
        }

        [Fact]
        public async Task ExportSoaRecord_Should_Filter_By_Currency()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportSoaRecord(new SoaRecordQueryInput
            {
                soa_currency = "CNY"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(2); // 表头 + 1条CNY数据
        }

        [Fact]
        public async Task ExportSoaRecord_Should_Have_Correct_Headers()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportSoaRecord(new SoaRecordQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Cells[1, 1].Value.ShouldBe("Account");
            ws.Cells[1, 2].Value.ShouldBe("Currency");
            ws.Cells[1, 7].Value.ShouldBe("Total Balance");
            ws.Cells[1, 8].Value.ShouldBe("Overdue Amount");
            ws.Cells[1, 10].Value.ShouldBe("Bank SWIFT");
        }

        [Fact]
        public async Task ExportSoaRecord_Should_Contain_Data_Values()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportSoaRecord(new SoaRecordQueryInput
            {
                soa_account = "EASINTHKG"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Cells[2, 1].Value.ShouldBe("EASINTHKG");
            ws.Cells[2, 2].Value.ShouldBe("CNY");
            ws.Cells[2, 7].Value.ShouldBe(142362820.43m);
            ws.Cells[2, 10].Value.ShouldBe("BKCHCNBJ300");
        }

        // ========== ExportArAgingSummary 测试 ==========

        [Fact]
        public async Task ExportArAgingSummary_Should_Return_Valid_Excel_Bytes()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput());

            bytes.ShouldNotBeNull();
            bytes.Length.ShouldBeGreaterThan(0);

            using var package = ReadExcelPackage(bytes);
            package.Workbook.Worksheets.Count.ShouldBe(1);
            var ws = package.Workbook.Worksheets[0];
            ws.Name.ShouldBe("AR Aging Summary");
        }

        [Fact]
        public async Task ExportArAgingSummary_Should_Export_All_Records_When_No_Filter()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(3); // 表头 + 2条数据
        }

        [Fact]
        public async Task ExportArAgingSummary_Should_Filter_By_Account_Code()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput
            {
                aas_account_code = "12865"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(2); // 表头 + 1条数据
        }

        [Fact]
        public async Task ExportArAgingSummary_Should_Filter_By_Period()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput
            {
                aas_period = "202610"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(2); // 表头 + 1条数据
        }

        [Fact]
        public async Task ExportArAgingSummary_Should_Have_Correct_Headers()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Cells[1, 1].Value.ShouldBe("Account Code");
            ws.Cells[1, 2].Value.ShouldBe("Invoice Currency");
            ws.Cells[1, 7].Value.ShouldBe("Invoice Amount");
            ws.Cells[1, 20].Value.ShouldBe("Local Equivalent");
        }

        [Fact]
        public async Task ExportArAgingSummary_Should_Contain_Data_Values()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 按 Id 降序，第一条应为 Id=2
            ws.Cells[2, 1].Value.ShouldBe("10000FOS");
            ws.Cells[2, 2].Value.ShouldBe("USD");
            ws.Cells[2, 7].Value.ShouldBe(5000m);
        }

        // ========== ExportNetArApMatching 测试 ==========

        [Fact]
        public async Task ExportNetArApMatching_Should_Return_Valid_Excel_Bytes()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput());

            bytes.ShouldNotBeNull();
            bytes.Length.ShouldBeGreaterThan(0);

            using var package = ReadExcelPackage(bytes);
            package.Workbook.Worksheets.Count.ShouldBe(1);
            var ws = package.Workbook.Worksheets[0];
            ws.Name.ShouldBe("Net AR&AP Matching");
        }

        [Fact]
        public async Task ExportNetArApMatching_Should_Export_All_Records_When_No_Filter()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(3); // 表头 + 2条数据
        }

        [Fact]
        public async Task ExportNetArApMatching_Should_Filter_By_AR_Account()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput
            {
                search_keyword = "10000FOS",
                ar_ap_type = "AR"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(2); // 表头 + 1条数据
        }

        [Fact]
        public async Task ExportNetArApMatching_Should_Filter_By_Currency()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput
            {
                currency = "CNY"
            });

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(3); // 表头 + 2条CNY数据
        }

        [Fact]
        public async Task ExportNetArApMatching_Should_Have_Correct_Headers()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Cells[1, 1].Value.ShouldBe("AR Account");
            ws.Cells[1, 2].Value.ShouldBe("AP Account");
            ws.Cells[1, 3].Value.ShouldBe("Currency");
            ws.Cells[1, 4].Value.ShouldBe("AR Invoice Amount");
            ws.Cells[1, 17].Value.ShouldBe("Match Status");
        }

        [Fact]
        public async Task ExportNetArApMatching_Should_Contain_Data_Values()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput());

            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            // 按 Id 降序，第一条应为 Id=2
            ws.Cells[2, 2].Value.ShouldBe("10000FOS"); // AP Account
            ws.Cells[2, 3].Value.ShouldBe("CNY");      // Currency
            ws.Cells[2, 5].Value.ShouldBe(264m);       // AP Invoice Amount
            ws.Cells[2, 17].Value.ShouldBe("imported"); // Match Status
        }

        // ========== 空数据测试 ==========

        [Fact]
        public async Task ExportArProfile_Should_Return_Empty_Excel_When_No_Data()
        {
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(new List<AR_PROFILE>().BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArProfile(new ArProfileQueryInput());

            bytes.ShouldNotBeNull();
            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(1); // 只有表头
        }

        [Fact]
        public async Task ExportSoaRecord_Should_Return_Empty_Excel_When_No_Data()
        {
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(new List<SOA_RECORD>().BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportSoaRecord(new SoaRecordQueryInput());

            bytes.ShouldNotBeNull();
            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(1);
        }

        [Fact]
        public async Task ExportArAgingSummary_Should_Return_Empty_Excel_When_No_Data()
        {
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(new List<AR_AGING_SUMMARY>().BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportArAgingSummary(new ArAgingSummaryQueryInput());

            bytes.ShouldNotBeNull();
            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(1);
        }

        [Fact]
        public async Task ExportNetArApMatching_Should_Return_Empty_Excel_When_No_Data()
        {
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(new List<NET_AR_AP_MATCHING>().BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var bytes = await app.ExportNetArApMatching(new NetArApMatchingQueryInput());

            bytes.ShouldNotBeNull();
            using var package = ReadExcelPackage(bytes);
            var ws = package.Workbook.Worksheets[0];
            ws.Dimension.Rows.ShouldBe(1);
        }
    }
}