using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ScreenManagementUserRightsAssineSomeMoreData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ScreenManagement",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[,]
                {
                    { 2, "Enforces that material weight is required when adding or editing an item categorized as a component.", "Material Weight", false, "Item Modify", "Mandatory Validation for Material Weight" },
                    { 3, "Enforces that material weight is required when adding or editing an item categorized as a component.", "Material Weight", false, "ItemWeight", "Mandatory Validation for Material Weight" },
                    { 4, "Enforces that material weight is required when adding or editing an item categorized as a component.", "Material Weight", false, "InputItem", "Mandatory Validation for Material Weight" },
                    { 5, "Enforces that material weight is required when adding or editing an item categorized as a component.", "Material Weight", false, "WordItem", "Mandatory Validation for Material Weight" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ScreenManagement",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ScreenManagement",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ScreenManagement",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ScreenManagement",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
