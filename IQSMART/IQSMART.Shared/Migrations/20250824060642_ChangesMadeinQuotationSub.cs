using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesMadeinQuotationSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GSTRate",
                table: "MfgQuoteSub",
                newName: "SgstRate");

            migrationBuilder.RenameColumn(
                name: "GSTAmount",
                table: "MfgQuoteSub",
                newName: "SgstAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "CgstAmount",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CgstRate",
                table: "MfgQuoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CostId",
                table: "MfgQuoteSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RFQ",
                table: "MfgQuoteSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TermsId",
                table: "MfgQuote",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuoteSub_CostId",
                table: "MfgQuoteSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuote_TermsId",
                table: "MfgQuote",
                column: "TermsId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgQuote_TermsAndConditions_TermsId",
                table: "MfgQuote",
                column: "TermsId",
                principalTable: "TermsAndConditions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgQuoteSub_CostCenter_CostId",
                table: "MfgQuoteSub",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgQuote_TermsAndConditions_TermsId",
                table: "MfgQuote");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgQuoteSub_CostCenter_CostId",
                table: "MfgQuoteSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgQuoteSub_CostId",
                table: "MfgQuoteSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgQuote_TermsId",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "CgstAmount",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "CgstRate",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "CostId",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "RFQ",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "TermsId",
                table: "MfgQuote");

            migrationBuilder.RenameColumn(
                name: "SgstRate",
                table: "MfgQuoteSub",
                newName: "GSTRate");

            migrationBuilder.RenameColumn(
                name: "SgstAmount",
                table: "MfgQuoteSub",
                newName: "GSTAmount");
        }
    }
}
