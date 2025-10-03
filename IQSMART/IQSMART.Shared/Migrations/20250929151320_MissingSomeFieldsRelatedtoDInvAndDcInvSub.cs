using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MissingSomeFieldsRelatedtoDInvAndDcInvSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoId",
                table: "MfgDcSub");

            migrationBuilder.RenameColumn(
                name: "RefPoId",
                table: "MfgDcSub",
                newName: "RefPoSubId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcSub_RefPoId",
                table: "MfgDcSub",
                newName: "IX_MfgDcSub_RefPoSubId");

            migrationBuilder.RenameColumn(
                name: "DcRemark",
                table: "MfgDc",
                newName: "MainRemarks");

            migrationBuilder.AddColumn<bool>(
                name: "ItemCancel",
                table: "MfgDcSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "MfgDcSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DcCancel",
                table: "MfgDc",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DcTally",
                table: "MfgDc",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoSubId",
                table: "MfgDcSub",
                column: "RefPoSubId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoSubId",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "ItemCancel",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "MfgDcSub");

            migrationBuilder.DropColumn(
                name: "DcCancel",
                table: "MfgDc");

            migrationBuilder.DropColumn(
                name: "DcTally",
                table: "MfgDc");

            migrationBuilder.RenameColumn(
                name: "RefPoSubId",
                table: "MfgDcSub",
                newName: "RefPoId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcSub_RefPoSubId",
                table: "MfgDcSub",
                newName: "IX_MfgDcSub_RefPoId");

            migrationBuilder.RenameColumn(
                name: "MainRemarks",
                table: "MfgDc",
                newName: "DcRemark");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoId",
                table: "MfgDcSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
