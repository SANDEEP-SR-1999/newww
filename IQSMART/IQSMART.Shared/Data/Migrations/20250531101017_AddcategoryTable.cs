using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddcategoryTable : Migration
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
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryDesc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryCode);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryCode", "CategoryDesc", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Basic materials used to produce goods, finished products, energy, or intermediate materials.", "RAW MATERIAL" },
                    { 2, "Individual parts or elements that are combined to form a complete product.", "COMPONENT" },
                    { 3, "The process of combining various components to create a finished product.", "ASSEMBLY" },
                    { 4, "Tools used to remove material from a workpiece to achieve the desired shape, size, and surface finish.", "CUTTING TOOLS" },
                    { 5, "Devices used to make measurements or display dimensional information.", "GAUGES & INSTRUMENTS" },
                    { 6, "Devices used to securely hold a workpiece in place during manufacturing processes.", "FIXTURES" },
                    { 7, "A group of components assembled together to form a part of a larger assembly.", "SUB-ASSEMBLY" },
                    { 8, "Goods that have undergone some processing and are used as inputs in the production of finished goods.", "SEMI-FINISHED GOODS" },
                    { 9, "Goods that have completed the manufacturing process but have not yet been sold or distributed to the end user.", "FINISHED GOODS" },
                    { 10, "Items purchased from external suppliers rather than manufactured in-house.", "BOUGHTOUT ITEMS" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
