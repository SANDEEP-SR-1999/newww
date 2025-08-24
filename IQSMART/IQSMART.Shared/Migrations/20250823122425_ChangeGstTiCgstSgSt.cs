using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeGstTiCgstSgSt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalGstRate",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "TotalIGstRate",
                table: "MfgQuote");

            migrationBuilder.RenameColumn(
                name: "TotalIGSTAmount",
                table: "MfgQuote",
                newName: "SGSTAmount");

            migrationBuilder.RenameColumn(
                name: "TotalGSTAmount",
                table: "MfgQuote",
                newName: "IGSTAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "CGSTAmount",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CGstRate",
                table: "MfgQuote",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "IGstRate",
                table: "MfgQuote",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SGstRate",
                table: "MfgQuote",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CGSTAmount",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "CGstRate",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "IGstRate",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "SGstRate",
                table: "MfgQuote");

            migrationBuilder.RenameColumn(
                name: "SGSTAmount",
                table: "MfgQuote",
                newName: "TotalIGSTAmount");

            migrationBuilder.RenameColumn(
                name: "IGSTAmount",
                table: "MfgQuote",
                newName: "TotalGSTAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalGstRate",
                table: "MfgQuote",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalIGstRate",
                table: "MfgQuote",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);
        }
    }
}
