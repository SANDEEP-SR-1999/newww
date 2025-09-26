using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ModifyNullableinMfgPo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "MfgPo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_MfgPoSub_RefQuoteSubId",
                table: "MfgPoSub",
                column: "RefQuoteSubId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgPo_ShipAddrsId",
                table: "MfgPo",
                column: "ShipAddrsId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgPo_CustomerIndirect_ShipAddrsId",
                table: "MfgPo",
                column: "ShipAddrsId",
                principalTable: "CustomerIndirect",
                principalColumn: "AltCustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgPoSub_MfgQuoteSub_RefQuoteSubId",
                table: "MfgPoSub",
                column: "RefQuoteSubId",
                principalTable: "MfgQuoteSub",
                principalColumn: "QuoteSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgPo_CustomerIndirect_ShipAddrsId",
                table: "MfgPo");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgPoSub_MfgQuoteSub_RefQuoteSubId",
                table: "MfgPoSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgPoSub_RefQuoteSubId",
                table: "MfgPoSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgPo_ShipAddrsId",
                table: "MfgPo");

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "MfgPo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
