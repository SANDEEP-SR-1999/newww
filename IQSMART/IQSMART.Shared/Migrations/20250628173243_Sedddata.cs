using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class Sedddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScreenManagements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Display = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Topic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreenManagements", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ScreenManagements",
                columns: new[] { "Id", "Description", "Display", "Required", "ScreenName", "Topic" },
                values: new object[,]
                {
                    { 1, "Main dashboard screen", "Dashboard", true, "Dashboard", "Overview" },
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScreenManagements");
        }
    }
}
