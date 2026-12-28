using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SjcEBooking.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddNetArApMissingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "nam_etd",
                table: "net_ar_ap_matching",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "nam_invoice_date",
                table: "net_ar_ap_matching",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nam_transaction_no",
                table: "net_ar_ap_matching",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nam_type",
                table: "net_ar_ap_matching",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nam_etd",
                table: "net_ar_ap_matching");

            migrationBuilder.DropColumn(
                name: "nam_invoice_date",
                table: "net_ar_ap_matching");

            migrationBuilder.DropColumn(
                name: "nam_transaction_no",
                table: "net_ar_ap_matching");

            migrationBuilder.DropColumn(
                name: "nam_type",
                table: "net_ar_ap_matching");
        }
    }
}
