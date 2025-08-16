using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddShipIdToQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShipAddrsId",
                table: "MfgQuote",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuote_ShipAddrsId",
                table: "MfgQuote",
                column: "ShipAddrsId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgQuote_CustomerIndirect_ShipAddrsId",
                table: "MfgQuote",
                column: "ShipAddrsId",
                principalTable: "CustomerIndirect",
                principalColumn: "AltCustId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgQuote_CustomerIndirect_ShipAddrsId",
                table: "MfgQuote");

            migrationBuilder.DropIndex(
                name: "IX_MfgQuote_ShipAddrsId",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "ShipAddrsId",
                table: "MfgQuote");
        }
    }
}
