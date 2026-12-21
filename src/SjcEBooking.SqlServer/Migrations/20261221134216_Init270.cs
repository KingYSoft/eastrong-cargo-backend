using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Init270 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_aging_summary",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    tth_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_detail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    aas_account_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    aas_invoice_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    aas_local_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    aas_exchange_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_aging_method = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    aas_period = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    aas_invoice_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_current_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_1_period_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_2_period_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_3_period_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_3plus_period_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_not_due_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_current_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_1_period_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_2_period_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_3_period_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_3plus_period_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_not_due_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_local_equivalent = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_overdue_inv = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    aas_overdue_local = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ar_aging_summary_pk", x => x.Id);
                },
                comment: "AR账龄汇总");

            migrationBuilder.CreateTable(
                name: "ar_debtor_group",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    adg_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    adg_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ar_debtor_group_pk", x => x.Id);
                },
                comment: "AR债务人组定义");

            migrationBuilder.CreateTable(
                name: "ar_import_log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    import_batch_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    import_year = table.Column<int>(type: "int", nullable: true),
                    import_week = table.Column<int>(type: "int", nullable: true),
                    upload_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    main_details_rows = table.Column<int>(type: "int", nullable: true),
                    statement_rows = table.Column<int>(type: "int", nullable: true),
                    outstanding_ar_rows = table.Column<int>(type: "int", nullable: true),
                    net_ar_ap_rows = table.Column<int>(type: "int", nullable: true),
                    detail_rows = table.Column<int>(type: "int", nullable: true),
                    operator_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    import_status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, defaultValue: "SUCCESS"),
                    error_message = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ar_import_log_pk", x => x.Id);
                },
                comment: "AR报表上传历史记录");

            migrationBuilder.CreateTable(
                name: "ar_profile",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    org_detail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_unloco = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_account_group = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_account_relationship = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_pay_to_override = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_multi_currency_pay = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_tax = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_adjusted_credit_limit = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    arp_use_settlement_group_limit = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_credit_approved = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_credit_on_hold = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_review_due = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_settlement_group = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ar_debtor_group = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_std_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_dsb_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_dsb_as_std_under = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_statement_pack = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_whs_inwards = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_whs_out = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    arp_whs_calc_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    arp_agreed_payment_method = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ar_profile_pk", x => x.Id);
                },
                comment: "AR账户扩展配置");

            migrationBuilder.CreateTable(
                name: "ar_settlement_group",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    asg_code = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    asg_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    asg_credit_limit = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    asg_temp_credit_increase = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    asg_temp_credit_increase_expiry = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    asg_adjusted_credit_limit = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    is_active = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ar_settlement_group_pk", x => x.Id);
                },
                comment: "AR结算组定义");

            migrationBuilder.CreateTable(
                name: "net_ar_ap_matching",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    ar_tth_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ap_tth_pk = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_ar_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_ap_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_ar_invoice_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_ap_invoice_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_net_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_ar_exchange_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_ap_exchange_rate = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_ar_local_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_ap_local_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_net_local_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    nam_job_number = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_house = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_master = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_transport_mode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_flight_vessel_voyage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    nam_match_status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, defaultValue: "UNMATCHED"),
                    nam_match_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("net_ar_ap_matching_pk", x => x.Id);
                },
                comment: "AR/AP净额抵扣匹配记录");

            migrationBuilder.CreateTable(
                name: "soa_record",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true, defaultValueSql: "NEWID()", comment: "GUID PK"),
                    org_detail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    org_header = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_currency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_cutoff_date = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_std_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_dsb_terms = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_total_balance = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    soa_overdue_amount = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                    soa_page_count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    soa_bank_swift = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_bank_account = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_bank_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_bank_pay_ref = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    soa_mail_payment_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    soa_status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, defaultValue: "PENDING"),
                    sys_company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    create_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    last_modify_user = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Last Modification Time"),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true, comment: "LastModifier User"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()", comment: "Creation Time"),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true, comment: "Creator User")
                },
                constraints: table =>
                {
                    table.PrimaryKey("soa_record_pk", x => x.Id);
                },
                comment: "对账单生成记录");

            migrationBuilder.CreateIndex(
                name: "IX_ar_aging_summary_account_currency_period",
                table: "ar_aging_summary",
                columns: new[] { "aas_account_code", "aas_invoice_currency", "aas_period" });

            migrationBuilder.CreateIndex(
                name: "IX_ar_aging_summary_org_period_method",
                table: "ar_aging_summary",
                columns: new[] { "org_detail", "aas_period", "aas_aging_method" });

            migrationBuilder.CreateIndex(
                name: "IX_ar_aging_summary_pk",
                table: "ar_aging_summary",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ar_aging_summary_tth_pk",
                table: "ar_aging_summary",
                column: "tth_pk");

            migrationBuilder.CreateIndex(
                name: "IX_ar_debtor_group_code_active_id",
                table: "ar_debtor_group",
                columns: new[] { "adg_code", "is_active", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ar_debtor_group_pk",
                table: "ar_debtor_group",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ar_import_log_batch_no",
                table: "ar_import_log",
                column: "import_batch_no");

            migrationBuilder.CreateIndex(
                name: "IX_ar_import_log_pk",
                table: "ar_import_log",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ar_import_log_year_week_active_id",
                table: "ar_import_log",
                columns: new[] { "import_year", "import_week", "is_active", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ar_profile_debtor_group",
                table: "ar_profile",
                column: "ar_debtor_group");

            migrationBuilder.CreateIndex(
                name: "IX_ar_profile_org_detail",
                table: "ar_profile",
                column: "org_detail");

            migrationBuilder.CreateIndex(
                name: "IX_ar_profile_org_header_active_id",
                table: "ar_profile",
                columns: new[] { "org_header", "is_active", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ar_profile_pk",
                table: "ar_profile",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_ar_profile_settlement_group",
                table: "ar_profile",
                column: "ar_settlement_group");

            migrationBuilder.CreateIndex(
                name: "IX_ar_settlement_group_code_active_id",
                table: "ar_settlement_group",
                columns: new[] { "asg_code", "is_active", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ar_settlement_group_pk",
                table: "ar_settlement_group",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_net_ar_ap_matching_accounts_currency",
                table: "net_ar_ap_matching",
                columns: new[] { "nam_ar_account", "nam_ap_account", "nam_currency" });

            migrationBuilder.CreateIndex(
                name: "IX_net_ar_ap_matching_ap_tth",
                table: "net_ar_ap_matching",
                column: "ap_tth_pk");

            migrationBuilder.CreateIndex(
                name: "IX_net_ar_ap_matching_ar_tth",
                table: "net_ar_ap_matching",
                column: "ar_tth_pk");

            migrationBuilder.CreateIndex(
                name: "IX_net_ar_ap_matching_pk",
                table: "net_ar_ap_matching",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_net_ar_ap_matching_status",
                table: "net_ar_ap_matching",
                column: "nam_match_status");

            migrationBuilder.CreateIndex(
                name: "IX_soa_record_account_date",
                table: "soa_record",
                columns: new[] { "soa_account", "soa_date" });

            migrationBuilder.CreateIndex(
                name: "IX_soa_record_org_detail_currency",
                table: "soa_record",
                columns: new[] { "org_detail", "soa_currency" });

            migrationBuilder.CreateIndex(
                name: "IX_soa_record_pk",
                table: "soa_record",
                column: "pk");

            migrationBuilder.CreateIndex(
                name: "IX_soa_record_status",
                table: "soa_record",
                column: "soa_status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_aging_summary");

            migrationBuilder.DropTable(
                name: "ar_debtor_group");

            migrationBuilder.DropTable(
                name: "ar_import_log");

            migrationBuilder.DropTable(
                name: "ar_profile");

            migrationBuilder.DropTable(
                name: "ar_settlement_group");

            migrationBuilder.DropTable(
                name: "net_ar_ap_matching");

            migrationBuilder.DropTable(
                name: "soa_record");
        }
    }
}
