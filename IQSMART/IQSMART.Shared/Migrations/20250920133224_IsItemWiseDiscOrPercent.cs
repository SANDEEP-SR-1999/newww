using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class IsItemWiseDiscOrPercent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLineDiscAmtorPcent",
                table: "MfgQuoteSub");

            migrationBuilder.AddColumn<bool>(
                name: "IsItemWiseDiscAmtOrPerReq",
                table: "MfgQuote",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsItemWiseDiscAmtOrPerReq",
                table: "MfgQuote");

            migrationBuilder.AddColumn<bool>(
                name: "IsLineDiscAmtorPcent",
                table: "MfgQuoteSub",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
