using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSomMoreFieldsInMfgQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PoTypeId",
                table: "MfgPo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MfgPo_PoTypeId",
                table: "MfgPo",
                column: "PoTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgPo_PoType_PoTypeId",
                table: "MfgPo",
                column: "PoTypeId",
                principalTable: "PoType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgPo_PoType_PoTypeId",
                table: "MfgPo");

            migrationBuilder.DropIndex(
                name: "IX_MfgPo_PoTypeId",
                table: "MfgPo");

            migrationBuilder.DropColumn(
                name: "PoTypeId",
                table: "MfgPo");
        }
    }
}
