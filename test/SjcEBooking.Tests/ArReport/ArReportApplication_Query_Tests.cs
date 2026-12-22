using Moq;
using MockQueryable.Moq;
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
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.ArReport
{
    public class ArReportApplication_Query_Tests
    {
        private readonly Mock<IRepositoryService> _mockRepoService;
        private readonly Mock<ISessionManager> _mockSessionManager;

        public ArReportApplication_Query_Tests()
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

        // ========== QueryImportLog 测试 ==========

        [Fact]
        public async Task QueryImportLog_Should_Return_All_Records_When_No_Filter()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(3);
            result.Items.Count.ShouldBe(3);
        }

        [Fact]
        public async Task QueryImportLog_Should_Filter_By_Year()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                import_year = 2026,
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.All(x => x.import_year == 2026).ShouldBeTrue();
        }

        [Fact]
        public async Task QueryImportLog_Should_Filter_By_Week()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                import_week = 1,
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].import_week.ShouldBe(1);
        }

        [Fact]
        public async Task QueryImportLog_Should_Filter_By_Status()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                import_status = "failed",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].import_status.ShouldBe("failed");
            result.Items[0].error_message.ShouldBe("Excel parse error");
        }

        [Fact]
        public async Task QueryImportLog_Should_Filter_By_Batch_No()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                import_batch_no = "AR-2026-W01",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].import_batch_no.ShouldStartWith("AR-2026-W01");
        }

        [Fact]
        public async Task QueryImportLog_Should_Order_By_Upload_Date_Desc()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.Items[0].upload_date.ShouldBe(new DateTime(2026, 1, 8));
            result.Items[1].upload_date.ShouldBe(new DateTime(2026, 1, 1));
            result.Items[2].upload_date.ShouldBe(new DateTime(2025, 12, 10));
        }

        [Fact]
        public async Task QueryImportLog_Should_Apply_Paging()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                SkipCount = 1,
                MaxResultCount = 1
            });

            result.TotalCount.ShouldBe(3);
            result.Items.Count.ShouldBe(1);
        }

        [Fact]
        public async Task QueryImportLog_Should_Map_Dto_Fields()
        {
            var data = CreateImportLogTestData();
            var mockRepo = new Mock<IArImportLogRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArImportLogRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryImportLog(new ArImportLogQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            var first = result.Items[0];
            first.pk.ShouldNotBeNull();
            first.import_batch_no.ShouldNotBeNull();
            first.import_year.ShouldNotBeNull();
            first.import_week.ShouldNotBeNull();
            first.upload_date.ShouldNotBeNull();
            first.operator_name.ShouldNotBeNull();
            first.import_status.ShouldNotBeNull();
        }

        // ========== QueryArProfile 测试 ==========

        [Fact]
        public async Task QueryArProfile_Should_Return_All_When_No_Filter()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArProfile(new ArProfileQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.Count.ShouldBe(2);
        }

        [Fact]
        public async Task QueryArProfile_Should_Filter_By_Org_Detail()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArProfile(new ArProfileQueryInput
            {
                org_detail = "EASINTHKG",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].org_detail.ShouldBe("EASINTHKG");
        }

        [Fact]
        public async Task QueryArProfile_Should_Filter_By_Credit_Approved()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArProfile(new ArProfileQueryInput
            {
                arp_credit_approved = "Y",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].arp_credit_approved.ShouldBe("Y");
        }

        [Fact]
        public async Task QueryArProfile_Should_Filter_By_Credit_On_Hold()
        {
            var data = CreateArProfileTestData();
            var mockRepo = new Mock<IArProfileRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArProfileRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArProfile(new ArProfileQueryInput
            {
                arp_credit_on_hold = "Y",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].arp_credit_on_hold.ShouldBe("Y");
        }

        // ========== QuerySoaRecord 测试 ==========

        [Fact]
        public async Task QuerySoaRecord_Should_Return_All_When_No_Filter()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QuerySoaRecord(new SoaRecordQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.Count.ShouldBe(2);
        }

        [Fact]
        public async Task QuerySoaRecord_Should_Filter_By_Account()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QuerySoaRecord(new SoaRecordQueryInput
            {
                soa_account = "EASINTHKG",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].soa_account.ShouldBe("EASINTHKG");
        }

        [Fact]
        public async Task QuerySoaRecord_Should_Filter_By_Currency()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QuerySoaRecord(new SoaRecordQueryInput
            {
                soa_currency = "CNY",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].soa_currency.ShouldBe("CNY");
        }

        [Fact]
        public async Task QuerySoaRecord_Should_Filter_By_Status()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QuerySoaRecord(new SoaRecordQueryInput
            {
                soa_status = "imported",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.All(x => x.soa_status == "imported").ShouldBeTrue();
        }

        [Fact]
        public async Task QuerySoaRecord_Should_Map_Bank_Info()
        {
            var data = CreateSoaRecordTestData();
            var mockRepo = new Mock<ISoaRecordRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.SoaRecordRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QuerySoaRecord(new SoaRecordQueryInput
            {
                soa_account = "EASINTHKG",
                SkipCount = 0,
                MaxResultCount = 100
            });

            var item = result.Items[0];
            item.soa_bank_swift.ShouldBe("BKCHCNBJ300");
            item.soa_bank_account.ShouldBe("446859251712");
            item.soa_total_balance.ShouldBe(142362820.43m);
            item.soa_overdue_amount.ShouldBe(141574767.68m);
        }

        // ========== QueryArAgingSummary 测试 ==========

        [Fact]
        public async Task QueryArAgingSummary_Should_Return_All_When_No_Filter()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArAgingSummary(new ArAgingSummaryQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.Count.ShouldBe(2);
        }

        [Fact]
        public async Task QueryArAgingSummary_Should_Filter_By_Account_Code()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArAgingSummary(new ArAgingSummaryQueryInput
            {
                aas_account_code = "12865",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].aas_account_code.ShouldBe("12865");
        }

        [Fact]
        public async Task QueryArAgingSummary_Should_Filter_By_Invoice_Currency()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArAgingSummary(new ArAgingSummaryQueryInput
            {
                aas_invoice_currency = "CNY",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].aas_invoice_currency.ShouldBe("CNY");
        }

        [Fact]
        public async Task QueryArAgingSummary_Should_Filter_By_Period()
        {
            var data = CreateArAgingSummaryTestData();
            var mockRepo = new Mock<IArAgingSummaryRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.ArAgingSummaryRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryArAgingSummary(new ArAgingSummaryQueryInput
            {
                aas_period = "202610",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].aas_period.ShouldBe("202610");
        }

        // ========== QueryNetArApMatching 测试 ==========

        [Fact]
        public async Task QueryNetArApMatching_Should_Return_All_When_No_Filter()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryNetArApMatching(new NetArApMatchingQueryInput
            {
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.Count.ShouldBe(2);
        }

        [Fact]
        public async Task QueryNetArApMatching_Should_Filter_By_AR_Account()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryNetArApMatching(new NetArApMatchingQueryInput
            {
                nam_ar_account = "10000FOS",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].nam_ar_account.ShouldBe("10000FOS");
            result.Items[0].nam_ar_invoice_amount.ShouldBe(52933.18m);
        }

        [Fact]
        public async Task QueryNetArApMatching_Should_Filter_By_AP_Account()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryNetArApMatching(new NetArApMatchingQueryInput
            {
                nam_ap_account = "10000FOS",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].nam_ap_account.ShouldBe("10000FOS");
            result.Items[0].nam_ap_invoice_amount.ShouldBe(264m);
        }

        [Fact]
        public async Task QueryNetArApMatching_Should_Filter_By_Currency()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryNetArApMatching(new NetArApMatchingQueryInput
            {
                nam_currency = "CNY",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.All(x => x.nam_currency == "CNY").ShouldBeTrue();
        }

        [Fact]
        public async Task QueryNetArApMatching_Should_Filter_By_Job_Number()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryNetArApMatching(new NetArApMatchingQueryInput
            {
                nam_job_number = "S00275901",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(1);
            result.Items[0].nam_job_number.ShouldBe("S00275901");
        }

        [Fact]
        public async Task QueryNetArApMatching_Should_Filter_By_Match_Status()
        {
            var data = CreateNetArApTestData();
            var mockRepo = new Mock<INetArApMatchingRepository>();
            mockRepo.Setup(x => x.GetAllReadonly()).Returns(data.BuildMock());
            _mockRepoService.SetupGet(x => x.NetArApMatchingRepository).Returns(mockRepo.Object);

            var app = CreateApplication();
            var result = await app.QueryNetArApMatching(new NetArApMatchingQueryInput
            {
                nam_match_status = "imported",
                SkipCount = 0,
                MaxResultCount = 100
            });

            result.TotalCount.ShouldBe(2);
            result.Items.All(x => x.nam_match_status == "imported").ShouldBeTrue();
        }
    }
}