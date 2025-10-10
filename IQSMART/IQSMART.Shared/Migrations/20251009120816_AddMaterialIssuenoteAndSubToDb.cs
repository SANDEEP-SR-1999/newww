using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialIssuenoteAndSubToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaterialIssNote",
                columns: table => new
                {
                    MINId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssueDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToWhom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: true),
                    MainRemark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsWithBom = table.Column<bool>(type: "bit", nullable: false),
                    AssyId = table.Column<int>(type: "int", nullable: true),
                    SubAssyId = table.Column<int>(type: "int", nullable: true),
                    ReqQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    StoreIssId = table.Column<int>(type: "int", nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssNote", x => x.MINId);
                    table.ForeignKey(
                        name: "FK_MaterialIssNote_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssNote_Item_AssyId",
                        column: x => x.AssyId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssNote_Stores_StoreIssId",
                        column: x => x.StoreIssId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MaterialIssNoteSub",
                columns: table => new
                {
                    MINSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MINId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UtlQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    IssueQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BatchNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Make = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RackNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssNoteSub", x => x.MINSubId);
                    table.ForeignKey(
                        name: "FK_MaterialIssNoteSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssNoteSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialIssNoteSub_MaterialIssNote_MINId",
                        column: x => x.MINId,
                        principalTable: "MaterialIssNote",
                        principalColumn: "MINId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 48, 48, "MaterialIssueNote" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 48, true, true, true, true, null, null, false, null, 48, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_AssyId",
                table: "MaterialIssNote",
                column: "AssyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_CostId",
                table: "MaterialIssNote",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_StoreIssId",
                table: "MaterialIssNote",
                column: "StoreIssId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNoteSub_CostId",
                table: "MaterialIssNoteSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNoteSub_ItemId",
                table: "MaterialIssNoteSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNoteSub_MINId",
                table: "MaterialIssNoteSub",
                column: "MINId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialIssNoteSub");

            migrationBuilder.DropTable(
                name: "MaterialIssNote");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 48);
        }
    }
}
