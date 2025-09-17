using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class QuoteNoAndSuffixisUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_MfgQuotes_QuoteNo",
                table: "MfgQuote");

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "MfgQuote",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuote_QuoteNo_Suffix",
                table: "MfgQuote",
                columns: new[] { "QuoteNo", "Suffix" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MfgQuote_QuoteNo_Suffix",
                table: "MfgQuote");

            migrationBuilder.AlterColumn<string>(
                name: "Suffix",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "UQ_MfgQuotes_QuoteNo",
                table: "MfgQuote",
                column: "QuoteNo",
                unique: true);
        }
    }
}
