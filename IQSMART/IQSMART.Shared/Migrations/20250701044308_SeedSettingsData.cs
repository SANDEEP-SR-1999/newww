using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class SeedSettingsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { "If enabled, the system will check whether the Material Weight is properly assigned for each component when saving an item.", "Material Weight", false, "Item", "Enable this option to validate component weight before saving the item." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[] { "Main dashboard screen", "Dashboard", true, "Dashboard", "Overview" });

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[,]
                {
                    { 2, "Manage sales data", "Sales", true, "Sales", "Sales Management" },
                    { 3, "Manage purchase entries", "Purchase", false, "Purchase", "Purchase Management" },
                    { 4, "Manage inventory and stock levels", "Inventory", false, "Inventory", "Stock Control" },
                    { 5, "System configuration and settings", "Settings", true, "Settings", "Configuration" },
                    { 6, "Main dashboard screen", "Dashboard", true, "Dashboard Limited", "Overview" },
                    { 7, "Manage sales data", "Sales", true, "Sales High", "Sales Management" },
                    { 8, "Manage purchase entries", "Purchase", false, "Purchase Work", "Purchase Management" },
                    { 9, "Manage inventory and stock levels", "Inventory", false, "Inventory Management", "Stock Control" },
                    { 10, "System configuration and settings", "Settings", true, "Settings hook", "Configuration" }
                });
        }
    }
}
