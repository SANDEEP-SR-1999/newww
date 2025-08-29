using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MfgQuoteAddNewFieldTotalGrossAmount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CgstAmount",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "IGSTAmount",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "LineTotal",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "SgstAmount",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "MfgQuote");

            migrationBuilder.AlterColumn<decimal>(
                name: "IGSTRate",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalGrossAmount",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalGrossAmount",
                table: "MfgQuote");

            migrationBuilder.AlterColumn<decimal>(
                name: "IGSTRate",
                table: "MfgQuoteSub",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AddColumn<decimal>(
                name: "CgstAmount",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "IGSTAmount",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LineTotal",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SgstAmount",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TaxType",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
