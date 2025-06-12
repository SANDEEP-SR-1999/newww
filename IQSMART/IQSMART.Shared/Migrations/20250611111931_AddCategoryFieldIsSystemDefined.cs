using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryFieldIsSystemDefined : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystemDefined",
                table: "Category",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 1,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 2,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 3,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 4,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 5,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 6,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 7,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 8,
                column: "IsSystemDefined",
                value: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "CategoryCode",
                keyValue: 9,
                column: "IsSystemDefined",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystemDefined",
                table: "Category");
        }
    }
}
