using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSCNGenAndSCNGenSUbToDbRelatedSomeChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Rate",
                table: "SCNGenSub",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "SubId",
                table: "SCNGenSub",
                newName: "SCNGenSubId");

            migrationBuilder.AddColumn<decimal>(
                name: "BalQty",
                table: "SCNGenSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Suffix",
                table: "SCNGen",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BalQty",
                table: "SCNGenSub");

            migrationBuilder.DropColumn(
                name: "Suffix",
                table: "SCNGen");

            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "SCNGenSub",
                newName: "Rate");

            migrationBuilder.RenameColumn(
                name: "SCNGenSubId",
                table: "SCNGenSub",
                newName: "SubId");
        }
    }
}
