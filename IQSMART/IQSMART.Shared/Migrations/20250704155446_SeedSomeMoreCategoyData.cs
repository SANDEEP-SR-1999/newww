using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class SeedSomeMoreCategoyData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryCode", "CategoryDesc", "CategoryName", "CreatedBy", "CreatedDate", "IsSystemDefined", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 10, "Fluids used to reduce friction and wear between surfaces in contact.", "OIL AND LUBRICANTS", null, null, true, null, null },
                    { 11, "Completed products ready for sale or delivery.", "FINISHED GOODS", null, null, true, null, null },
                    { 12, "Replaceable cutting edges or tips used in machining operations.", "INSERTS", null, null, true, null, null },
                    { 13, "Physical assets used in production, such as machinery and equipment.", "CAPITAL GOODS", null, null, true, null, null },
                    { 14, "Mechanical components like screws, bolts, and nuts used to join objects together.", "FASTENERS", null, null, true, null, null },
                    { 15, "Standardized items used commonly across different processes or assemblies.", "STD ITEM", null, null, true, null, null },
                    { 16, "General tools and equipment used in manufacturing or maintenance.", "HARDWARE", null, null, true, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 16);
        }
    }
}
