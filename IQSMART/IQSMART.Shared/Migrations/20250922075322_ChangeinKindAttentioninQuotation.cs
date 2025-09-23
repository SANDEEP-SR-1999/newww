using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeinKindAttentioninQuotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgQuote_ContactPerson_ContactId",
                table: "MfgQuote");

            migrationBuilder.DropIndex(
                name: "IX_MfgQuote_ContactId",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "ContactId",
                table: "MfgQuote");

            migrationBuilder.AddColumn<string>(
                name: "KindOfAttention",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "QuotationTally",
                table: "MfgQuote",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KindOfAttention",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "QuotationTally",
                table: "MfgQuote");

            migrationBuilder.AddColumn<int>(
                name: "ContactId",
                table: "MfgQuote",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuote_ContactId",
                table: "MfgQuote",
                column: "ContactId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgQuote_ContactPerson_ContactId",
                table: "MfgQuote",
                column: "ContactId",
                principalTable: "ContactPerson",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
