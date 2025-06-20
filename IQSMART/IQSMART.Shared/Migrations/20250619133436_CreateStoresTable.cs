using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class CreateStoresTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    StoreId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoreName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    StoreDesc = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CanIssue = table.Column<bool>(type: "bit", nullable: false),
                    CanAdd = table.Column<bool>(type: "bit", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.StoreId);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 7, 7, "Store" });

            migrationBuilder.InsertData(
                table: "Stores",
                columns: new[] { "StoreId", "CanAdd", "CanIssue", "CreatedBy", "CreatedDate", "IsSystemDefined", "ModifiedBy", "ModifiedDate", "StoreDesc", "StoreName" },
                values: new object[,]
                {
                    { 1, true, true, null, null, true, null, null, "Central store for all incoming and outgoing materials.", "MAIN STORE" },
                    { 2, true, false, null, null, true, null, null, "Stores all materials received directly from vendors.", "PURCHASE STORE" },
                    { 3, true, false, null, null, true, null, null, "Used for storing items related to subcontract operations.", "SUB-CONTRACT STORE" },
                    { 4, true, false, null, null, true, null, null, "Used for managing labour-related tools and materials.", "LABOUR STORE" },
                    { 5, true, false, null, null, true, null, null, "Holds raw materials and components for internal production use.", "PRODUCTION STORE" },
                    { 6, true, true, null, null, true, null, null, "Stores all rejected or defective materials after quality checks.", "REJECTION STORE" },
                    { 7, true, true, null, null, true, null, null, "Stores items that need rework or correction before reuse.", "REWORK STORE" },
                    { 8, true, true, null, null, true, null, null, "Stores finished products ready for dispatch or delivery.", "FINISH GOODS (FG) STORE" },
                    { 9, true, true, null, null, true, null, null, "Handles items tracked and moved via route cards in production.", "ROUTECARD STORE" }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 7, true, true, true, true, null, null, false, null, 7, null, null, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stores");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
