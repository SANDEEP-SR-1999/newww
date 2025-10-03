using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMfgPoToMfgPoSubForeignReferenceinDc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoSubId",
                table: "MfgDcSub");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_MfgPoSub_RefPoSubId",
                table: "MfgDcSub",
                column: "RefPoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_MfgPoSub_RefPoSubId",
                table: "MfgDcSub");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoSubId",
                table: "MfgDcSub",
                column: "RefPoSubId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
