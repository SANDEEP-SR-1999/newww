using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddDcInvAndDcInvSubToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MfgDcInv",
                columns: table => new
                {
                    DcInvId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Prefix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DcNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DcDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DcDateT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PoNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PoDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModeOfTrasnport = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubSupplyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StoreId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    AltCustId = table.Column<int>(type: "int", nullable: true),
                    eSugamNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    eSugamDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Towards = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DcRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WithoutPoDc = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MfgDcInv", x => x.DcInvId);
                    table.ForeignKey(
                        name: "FK_MfgDcInv_CustomerIndirect_AltCustId",
                        column: x => x.AltCustId,
                        principalTable: "CustomerIndirect",
                        principalColumn: "AltCustId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MfgDcInv_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MfgDcInvSub",
                columns: table => new
                {
                    DcInvSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DcInvId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    LineId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    PoBalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefPoId = table.Column<int>(type: "int", nullable: false),
                    RefPoNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefPoDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PoDueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TypeOfPo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MfgDcInvSub", x => x.DcInvSubId);
                    table.ForeignKey(
                        name: "FK_MfgDcInvSub_CostCenter_CostId",
                        column: x => x.CostId,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MfgDcInvSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MfgDcInvSub_MfgDcInv_DcInvId",
                        column: x => x.DcInvId,
                        principalTable: "MfgDcInv",
                        principalColumn: "DcInvId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 42, 42, "Mfg-DC" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 42, true, true, true, true, null, null, false, null, 42, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInv_AltCustId",
                table: "MfgDcInv",
                column: "AltCustId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInv_CustId",
                table: "MfgDcInv",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInvSub_CostId",
                table: "MfgDcInvSub",
                column: "CostId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInvSub_DcInvId",
                table: "MfgDcInvSub",
                column: "DcInvId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInvSub_ItemId",
                table: "MfgDcInvSub",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MfgDcInvSub");

            migrationBuilder.DropTable(
                name: "MfgDcInv");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 42);
        }
    }
}
