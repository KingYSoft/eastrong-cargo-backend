using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddArAgingSummaryDetailFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "aas_account_name",
                table: "ar_aging_summary",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aas_aging_bucket",
                table: "ar_aging_summary",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "aas_aging_days",
                table: "ar_aging_summary",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aas_branch",
                table: "ar_aging_summary",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "aas_due_date",
                table: "ar_aging_summary",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aas_house_ref",
                table: "ar_aging_summary",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "aas_invoice_date",
                table: "ar_aging_summary",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aas_invoice_no",
                table: "ar_aging_summary",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "aas_job_number",
                table: "ar_aging_summary",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "aas_account_name",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_aging_bucket",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_aging_days",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_branch",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_due_date",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_house_ref",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_invoice_date",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_invoice_no",
                table: "ar_aging_summary");

            migrationBuilder.DropColumn(
                name: "aas_job_number",
                table: "ar_aging_summary");
        }
    }
}
