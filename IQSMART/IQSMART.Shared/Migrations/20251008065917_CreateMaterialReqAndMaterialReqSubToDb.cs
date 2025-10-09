using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class CreateMaterialReqAndMaterialReqSubToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaterialReq",
                columns: table => new
                {
                    MreqId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsPurchOrSubCon = table.Column<bool>(type: "bit", nullable: false),
                    IsGeneral = table.Column<bool>(type: "bit", nullable: false),
                    MreqNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MreqDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MreqDateNow = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustId = table.Column<int>(type: "int", nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: true),
                    AssyId = table.Column<int>(type: "int", nullable: true),
                    AssemblyItemId = table.Column<int>(type: "int", nullable: true),
                    SubAssyId = table.Column<int>(type: "int", nullable: true),
                    SubAssemblyItemId = table.Column<int>(type: "int", nullable: true),
                    MreqCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel1 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel2 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel3 = table.Column<bool>(type: "bit", nullable: false),
                    IsLevel4 = table.Column<bool>(type: "bit", nullable: false),
                    Level1Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level2Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level3Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level4Sign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KindAttn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastApproved = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MainRemark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PRTally = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialReq", x => x.MreqId);
                    table.ForeignKey(
                        name: "FK_MaterialReq_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReq_Item_AssemblyItemId",
                        column: x => x.AssemblyItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReq_Item_SubAssemblyItemId",
                        column: x => x.SubAssemblyItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReq_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialReqSub",
                columns: table => new
                {
                    MreqSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MreqId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    QtyReq = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    PurchQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemCancel = table.Column<bool>(type: "bit", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    CostId = table.Column<int>(type: "int", nullable: true),
                    TotalGross = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialReqSub", x => x.MreqSubId);
                    table.ForeignKey(
                        name: "FK_MaterialReqSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReqSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialReqSub_MaterialReq_MreqId",
                        column: x => x.MreqId,
                        principalTable: "MaterialReq",
                        principalColumn: "MreqId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialReqSub_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 47, 47, "MaterialRequisition" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 47, true, true, true, true, null, null, false, null, 47, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_AssemblyItemId",
                table: "MaterialReq",
                column: "AssemblyItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_CustId",
                table: "MaterialReq",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_StoreId",
                table: "MaterialReq",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReq_SubAssemblyItemId",
                table: "MaterialReq",
                column: "SubAssemblyItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_CostId",
                table: "MaterialReqSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_ItemId",
                table: "MaterialReqSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_MreqId",
                table: "MaterialReqSub",
                column: "MreqId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReqSub_VendorCode",
                table: "MaterialReqSub",
                column: "VendorCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialReqSub");

            migrationBuilder.DropTable(
                name: "MaterialReq");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 47);
        }
    }
}
