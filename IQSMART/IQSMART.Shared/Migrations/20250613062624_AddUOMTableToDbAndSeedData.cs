using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddUOMTableToDbAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UOM",
                columns: table => new
                {
                    UnitCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UnitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UOM", x => x.UnitCode);
                });

            migrationBuilder.InsertData(
                table: "UOM",
                columns: new[] { "UnitCode", "IsSystemDefined", "UnitDescription" },
                values: new object[,]
                {
                    { "BAG", true, "BAGS" },
                    { "BAL", true, "BALE" },
                    { "BDL", true, "BUNDLES" },
                    { "BKL", true, "BUCKLES" },
                    { "BOU", true, "BILLION OF UNITS" },
                    { "BOX", true, "BOX" },
                    { "BTL", true, "BOTTLES" },
                    { "BUN", true, "BUNCHES" },
                    { "CAN", true, "CANS" },
                    { "CBM", true, "CUBIC METERS" },
                    { "CCM", true, "CUBIC CENTIMETERS" },
                    { "CMS", true, "CENTIMETERS" },
                    { "CTN", true, "CARTONS" },
                    { "DOZ", true, "DOZENS" },
                    { "DRM", true, "DRUMS" },
                    { "GGK", true, "GREAT GROSS" },
                    { "GMS", true, "GRAMMES" },
                    { "GRS", true, "GROSS" },
                    { "GYD", true, "GROSS YARDS" },
                    { "HRS", true, "HOURS" },
                    { "KGS", true, "KILOGRAMS" },
                    { "KLR", true, "KILOLITRE" },
                    { "KME", true, "KILOMETRE" },
                    { "LTR", true, "LITRES" },
                    { "MLS", true, "MILLI LITRES" },
                    { "MLT", true, "MILILITRE" },
                    { "MM", true, "Mili Meter" },
                    { "MTR", true, "METERS" },
                    { "MTS", true, "METRIC TON" },
                    { "NOS", true, "NUMBERS" },
                    { "OTH", true, "OTHERS" },
                    { "PAC", true, "PACKS" },
                    { "PCS", true, "PIECES" },
                    { "PRS", true, "PAIRS" },
                    { "QTL", true, "QUINTAL" },
                    { "ROL", true, "ROLLS" },
                    { "SCM", true, "Square Centimeter" },
                    { "SET", true, "SETS" },
                    { "SQF", true, "SQUARE FEET" },
                    { "SQM", true, "SQUARE METERS" },
                    { "SQY", true, "SQUARE YARDS" },
                    { "TBS", true, "TABLETS" },
                    { "TGM", true, "TEN GROSS" },
                    { "THD", true, "THOUSANDS" },
                    { "TON", true, "TONNES" },
                    { "TUB", true, "TUBES" },
                    { "UGS", true, "US GALLONS" },
                    { "UNT", true, "UNITS" },
                    { "YDS", true, "YARDS" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UOM");
        }
    }
}
