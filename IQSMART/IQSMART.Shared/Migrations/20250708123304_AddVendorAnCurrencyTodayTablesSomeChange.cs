using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddVendorAnCurrencyTodayTablesSomeChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 21,
                column: "ScreenCode",
                value: 21);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 21,
                column: "ScreenCode",
                value: 19);
        }
    }
}
