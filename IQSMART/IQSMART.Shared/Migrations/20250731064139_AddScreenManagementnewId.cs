using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddScreenManagementnewId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 1,
                column: "ScreenName",
                value: "Items");

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { 2, "Enable this option if you want to grant users the ability to manage or lead operations within a specific state or region.", "Assign State Leads", false, "Users", "Allow assigning specific users as state-level leads" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 1,
                column: "ScreenName",
                value: "Item");
        }
    }
}
