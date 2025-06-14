using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddnewFieldIncurrencyAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystemDefined",
                table: "Currency",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "Currency",
                columns: new[] { "CurrId", "CreatedBy", "CreatedDate", "CurrName", "CurrSub", "IsSystemDefined", "ModifiedBy", "ModifiedDate", "Symbol" },
                values: new object[,]
                {
                    { 1, null, null, "Rupees", "Paise", true, null, null, "₹" },
                    { 2, null, null, "US Dollar", "Cent", true, null, null, "$" },
                    { 3, null, null, "Euro", "Cent", true, null, null, "€" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Currency",
                keyColumn: "CurrId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Currency",
                keyColumn: "CurrId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Currency",
                keyColumn: "CurrId",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "IsSystemDefined",
                table: "Currency");
        }
    }
}
