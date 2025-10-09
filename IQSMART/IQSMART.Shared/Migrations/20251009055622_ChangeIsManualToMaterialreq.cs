using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeIsManualToMaterialreq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsGeneral",
                table: "MaterialReq",
                newName: "IsManual");

            migrationBuilder.AddColumn<int>(
                name: "RefPoSubId",
                table: "MaterialReqSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_RefPoSubId",
                table: "MaterialReqSub",
                column: "RefPoSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReqSub_MfgPoSub_RefPoSubId",
                table: "MaterialReqSub",
                column: "RefPoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReqSub_MfgPoSub_RefPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReqSub_RefPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.DropColumn(
                name: "RefPoSubId",
                table: "MaterialReqSub");

            migrationBuilder.RenameColumn(
                name: "IsManual",
                table: "MaterialReq",
                newName: "IsGeneral");
        }
    }
}
