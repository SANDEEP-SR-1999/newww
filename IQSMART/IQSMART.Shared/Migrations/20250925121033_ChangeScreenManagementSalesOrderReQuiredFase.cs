using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeScreenManagementSalesOrderReQuiredFase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 3,
                column: "Required",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 3,
                column: "Required",
                value: true);
        }
    }
}
