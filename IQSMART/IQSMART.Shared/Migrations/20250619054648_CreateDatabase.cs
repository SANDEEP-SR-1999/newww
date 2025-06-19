using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class CreateDatabase : Migration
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
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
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
                name: "Currency",
                columns: table => new
                {
                    CurrId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrSub = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currency", x => x.CurrId);
                });

            migrationBuilder.CreateTable(
                name: "Screens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenCode = table.Column<int>(type: "int", nullable: false),
                    ScreenName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "State",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateCode = table.Column<int>(type: "int", nullable: false),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_State", x => x.StateId);
                });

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

            migrationBuilder.CreateTable(
                name: "UserRights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScreenCode = table.Column<int>(type: "int", nullable: false),
                    CanView = table.Column<bool>(type: "bit", nullable: false),
                    CanCreate = table.Column<bool>(type: "bit", nullable: false),
                    CanEdit = table.Column<bool>(type: "bit", nullable: false),
                    CanDelete = table.Column<bool>(type: "bit", nullable: false),
                    IsHide = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRights_Screens_ScreenCode",
                        column: x => x.ScreenCode,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRights_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryCode", "CategoryDesc", "CategoryName", "CreatedBy", "CreatedDate", "IsSystemDefined", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "Basic unprocessed materials used in the manufacturing of products.", "RAW MATERIAL", null, null, true, null, null },
                    { 2, "Individual parts or elements that make up a final product or assembly.", "COMPONENT", null, null, true, null, null },
                    { 3, "A group of components put together to form a complete unit or system.", "ASSEMBLY", null, null, true, null, null },
                    { 4, "Tools used to remove material from a workpiece through cutting operations.", "CUTTING TOOLS", null, null, true, null, null },
                    { 5, "Devices used for measuring, inspecting, or testing during production.", "GAUGES & INSTRUMENTS", null, null, true, null, null },
                    { 6, "Custom supports or holders used to securely position workpieces during manufacturing.", "FIXTURES", null, null, true, null, null },
                    { 7, "An assembled unit that is part of a larger final assembly.", "SUB-ASSEMBLY", null, null, true, null, null },
                    { 8, "Partially completed products that require further processing before becoming final goods.", "SEMI-FINISHED GOODS", null, null, true, null, null },
                    { 9, "Standard items purchased from vendors and used directly in production or assembly.", "BOUGHTOUT ITEMS", null, null, true, null, null }
                });

            migrationBuilder.InsertData(
                table: "Currency",
                columns: new[] { "CurrId", "CreatedBy", "CreatedDate", "CurrName", "CurrSub", "IsSystemDefined", "ModifiedBy", "ModifiedDate", "Symbol" },
                values: new object[,]
                {
                    { 1, null, null, "Rupees", "Paise", true, null, null, "₹" },
                    { 2, null, null, "US Dollar", "Cent", true, null, null, "$" },
                    { 3, null, null, "Euro", "Cent", true, null, null, "€" }
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 1, 1, "User" },
                    { 2, 2, "Category" },
                    { 3, 3, "UOM" },
                    { 4, 4, "State" },
                    { 5, 5, "Currency" },
                    { 6, 6, "User Rights" }
                });

            migrationBuilder.InsertData(
                table: "State",
                columns: new[] { "StateId", "IsSystemDefined", "StateCode", "StateName" },
                values: new object[,]
                {
                    { 1, true, 1, "JAMMU AND KASHMIR" },
                    { 2, true, 2, "HIMACHAL PRADESH" },
                    { 3, true, 3, "PUNJAB" },
                    { 4, true, 4, "CHANDIGARH" },
                    { 5, true, 5, "UTTARAKHAND" },
                    { 6, true, 6, "HARYANA" },
                    { 7, true, 7, "DELHI" },
                    { 8, true, 8, "RAJASTHAN" },
                    { 9, true, 9, "UTTAR PRADESH" },
                    { 10, true, 10, "BIHAR" },
                    { 11, true, 11, "SIKKIM" },
                    { 12, true, 12, "ARUNACHAL PRADESH" },
                    { 13, true, 13, "NAGALAND" },
                    { 14, true, 14, "MANIPUR" },
                    { 15, true, 15, "MIZORAM" },
                    { 16, true, 16, "TRIPURA" },
                    { 17, true, 17, "MEGHALAYA" },
                    { 18, true, 18, "ASSAM" },
                    { 19, true, 19, "WEST BENGAL" },
                    { 20, true, 20, "JHARKHAND" },
                    { 21, true, 21, "ODISHA" },
                    { 22, true, 22, "CHHATTISGARH" },
                    { 23, true, 23, "MADHYA PRADESH" },
                    { 24, true, 24, "GUJARAT" },
                    { 25, true, 25, "DAMAN AND DIU" },
                    { 26, true, 26, "DADRA AND NAGAR HAVELI" },
                    { 27, true, 27, "MAHARASHTRA" },
                    { 28, true, 29, "KARNATAKA" },
                    { 29, true, 30, "GOA" },
                    { 30, true, 31, "LAKSHADWEEP" },
                    { 31, true, 32, "KERALA" },
                    { 32, true, 33, "TAMIL NADU" },
                    { 33, true, 34, "PUDUCHERRY" },
                    { 34, true, 35, "ANDAMAN AND NICOBAR" },
                    { 35, true, 36, "TELANGANA" },
                    { 36, true, 37, "ANDHRA PRADESH" },
                    { 37, true, 38, "LADAKH" },
                    { 38, true, 96, "OTHER COUNTRIES" },
                    { 39, true, 97, "Other Territory" },
                    { 40, false, 99, "OTHER COUNTRIES" }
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

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "IsActive", "PhoneNumber", "Role", "UserName", "UserPassword", "email_id" },
                values: new object[] { 1, true, "9999999999", 0, "Administrator", "AQAAAAIAAYagAAAAEBDHR4whgjIYMVkEU8I4FUjARxtH1DI/eoKgzld07jJ5NSwY+iIDLIiFRt7Q1YxcYQ==", "admin@example.com" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 1, true, true, true, true, null, null, false, null, 1, null, null, 1 },
                    { 2, true, true, true, true, null, null, false, null, 2, null, null, 1 },
                    { 3, true, true, true, true, null, null, false, null, 3, null, null, 1 },
                    { 4, true, true, true, true, null, null, false, null, 4, null, null, 1 },
                    { 5, true, true, true, true, null, null, false, null, 5, null, null, 1 },
                    { 6, true, true, true, true, null, null, false, null, 6, null, null, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserRights_ScreenCode",
                table: "UserRights",
                column: "ScreenCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserRights_UserId",
                table: "UserRights",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Currency");

            migrationBuilder.DropTable(
                name: "State");

            migrationBuilder.DropTable(
                name: "UOM");

            migrationBuilder.DropTable(
                name: "UserRights");

            migrationBuilder.DropTable(
                name: "Screens");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
