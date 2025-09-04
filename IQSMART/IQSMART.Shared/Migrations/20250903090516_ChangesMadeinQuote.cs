using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesMadeinQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KindAttn",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "KindAttn",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
