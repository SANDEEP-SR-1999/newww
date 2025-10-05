using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveShedulePoToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgPo_TermsAndConditions_TermsId",
                table: "MfgPo");

            migrationBuilder.DropIndex(
                name: "IX_MfgPo_TermsId",
                table: "MfgPo");

            migrationBuilder.DropColumn(
                name: "IsSchPO",
                table: "MfgPo");

            migrationBuilder.DropColumn(
                name: "TermsId",
                table: "MfgPo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSchPO",
                table: "MfgPo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TermsId",
                table: "MfgPo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MfgPo_TermsId",
                table: "MfgPo",
                column: "TermsId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgPo_TermsAndConditions_TermsId",
                table: "MfgPo",
                column: "TermsId",
                principalTable: "TermsAndConditions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
