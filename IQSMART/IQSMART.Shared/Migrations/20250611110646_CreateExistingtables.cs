using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class CreateExistingtables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    CategoryCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CategoryDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryCode);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserPassword = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    email_id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryCode", "CategoryDesc", "CategoryName", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "Basic unprocessed materials used in the manufacturing of products.", "RAW MATERIAL", null, null, null, null },
                    { 2, "Individual parts or elements that make up a final product or assembly.", "COMPONENT", null, null, null, null },
                    { 3, "A group of components put together to form a complete unit or system.", "ASSEMBLY", null, null, null, null },
                    { 4, "Tools used to remove material from a workpiece through cutting operations.", "CUTTING TOOLS", null, null, null, null },
                    { 5, "Devices used for measuring, inspecting, or testing during production.", "GAUGES & INSTRUMENTS", null, null, null, null },
                    { 6, "Custom supports or holders used to securely position workpieces during manufacturing.", "FIXTURES", null, null, null, null },
                    { 7, "An assembled unit that is part of a larger final assembly.", "SUB-ASSEMBLY", null, null, null, null },
                    { 8, "Partially completed products that require further processing before becoming final goods.", "SEMI-FINISHED GOODS", null, null, null, null },
                    { 9, "Standard items purchased from vendors and used directly in production or assembly.", "BOUGHTOUT ITEMS", null, null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
