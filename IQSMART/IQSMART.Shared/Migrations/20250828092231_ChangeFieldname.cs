using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeFieldname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SGSTAmount",
                table: "MfgQuote",
                newName: "TotalSGSTAmount");

            migrationBuilder.RenameColumn(
                name: "MainDiscount",
                table: "MfgQuote",
                newName: "TotalIGSTAmount");

            migrationBuilder.RenameColumn(
                name: "IGSTAmount",
                table: "MfgQuote",
                newName: "TotalDiscount");

            migrationBuilder.RenameColumn(
                name: "CGSTAmount",
                table: "MfgQuote",
                newName: "TotalCGSTAmount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalSGSTAmount",
                table: "MfgQuote",
                newName: "SGSTAmount");

            migrationBuilder.RenameColumn(
                name: "TotalIGSTAmount",
                table: "MfgQuote",
                newName: "MainDiscount");

            migrationBuilder.RenameColumn(
                name: "TotalDiscount",
                table: "MfgQuote",
                newName: "IGSTAmount");

            migrationBuilder.RenameColumn(
                name: "TotalCGSTAmount",
                table: "MfgQuote",
                newName: "CGSTAmount");
        }
    }
}
