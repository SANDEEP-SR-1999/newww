using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddMfgQuoteAndMfgQuoteSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupingSub_Factors_Factors",
                table: "GroupingSub");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupingSub_Process_Processid",
                table: "GroupingSub");

            migrationBuilder.DropForeignKey(
                name: "FK_Item_RawMaterial_RmId",
                table: "Item");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSub_Customer_CustomerId",
                table: "ItemSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSub_Vendor_VendorId",
                table: "ItemSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessFlowChart_Machine_MachId",
                table: "ProcessFlowChart");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessFlowChart_RawMaterial_ScrapEndBit",
                table: "ProcessFlowChart");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessFlowChart_Vendor_VendorCode",
                table: "ProcessFlowChart");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAuthority_Users_UserId",
                table: "UserAuthority");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Staff_StaffId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorContact_Vendor_VendorCode",
                table: "VendorContact");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorInDirect_Vendor_VendorCode",
                table: "VendorInDirect");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "TotalWorkingHours",
                table: "ShiftAllocation",
                type: "time",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AlterColumn<string>(
                name: "ShiftName",
                table: "ShiftAllocation",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ShiftCode",
                table: "ShiftAllocation",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "ShiftAllocation",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "ShiftAllocation",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ShiftAllocation",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "MfgQuote",
                columns: table => new
                {
                    QuoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MfgOrLab = table.Column<bool>(type: "bit", nullable: false),
                    QuoteNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuoteDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QuoteDateNow = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CustId = table.Column<int>(type: "int", nullable: false),
                    KindAttn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfItems = table.Column<int>(type: "int", nullable: true),
                    MainRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrId = table.Column<int>(type: "int", nullable: false),
                    TodayVal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    RefEnqNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefEnqDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PayTerms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryTems = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiscAmtOrPer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainDiscount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    FreightCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    PackingAmtOrPer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackingCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    InsuranceAmtOrPer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuranceCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalGstRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    TotalGSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalIGstRate = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    TotalIGSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    OtherCharges = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    TotalBasicAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MfgQuote", x => x.QuoteId);
                    table.ForeignKey(
                        name: "FK_MfgQuote_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MfgQuote_Customer_CustId",
                        column: x => x.CustId,
                        principalTable: "Customer",
                        principalColumn: "CustId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MfgQuoteSub",
                columns: table => new
                {
                    QuoteSubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuoteId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    BalQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Quotetally = table.Column<bool>(type: "bit", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GrossAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    BasicAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GSTRate = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    GSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    IGSTRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IGSTAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MfgQuoteSub", x => x.QuoteSubId);
                    table.ForeignKey(
                        name: "FK_MfgQuoteSub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MfgQuoteSub_MfgQuote_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "MfgQuote",
                        principalColumn: "QuoteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 36, 36, "Mfg-Quotation" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 36, true, true, true, true, null, null, false, null, 36, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuote_CurrId",
                table: "MfgQuote",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuote_CustId",
                table: "MfgQuote",
                column: "CustId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuoteSub_ItemId",
                table: "MfgQuoteSub",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgQuoteSub_QuoteId",
                table: "MfgQuoteSub",
                column: "QuoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupingSub_Factors_Factors",
                table: "GroupingSub",
                column: "Factors",
                principalTable: "Factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupingSub_Process_Processid",
                table: "GroupingSub",
                column: "Processid",
                principalTable: "Process",
                principalColumn: "ProcessId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Item_RawMaterial_RmId",
                table: "Item",
                column: "RmId",
                principalTable: "RawMaterial",
                principalColumn: "RMId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSub_Customer_CustomerId",
                table: "ItemSub",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSub_Vendor_VendorId",
                table: "ItemSub",
                column: "VendorId",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessFlowChart_Machine_MachId",
                table: "ProcessFlowChart",
                column: "MachId",
                principalTable: "Machine",
                principalColumn: "MachineId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessFlowChart_RawMaterial_ScrapEndBit",
                table: "ProcessFlowChart",
                column: "ScrapEndBit",
                principalTable: "RawMaterial",
                principalColumn: "RMId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessFlowChart_Vendor_VendorCode",
                table: "ProcessFlowChart",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAuthority_Users_UserId",
                table: "UserAuthority",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Staff_StaffId",
                table: "Users",
                column: "StaffId",
                principalTable: "Staff",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VendorContact_Vendor_VendorCode",
                table: "VendorContact",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VendorInDirect_Vendor_VendorCode",
                table: "VendorInDirect",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupingSub_Factors_Factors",
                table: "GroupingSub");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupingSub_Process_Processid",
                table: "GroupingSub");

            migrationBuilder.DropForeignKey(
                name: "FK_Item_RawMaterial_RmId",
                table: "Item");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSub_Customer_CustomerId",
                table: "ItemSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSub_Vendor_VendorId",
                table: "ItemSub");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessFlowChart_Machine_MachId",
                table: "ProcessFlowChart");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessFlowChart_RawMaterial_ScrapEndBit",
                table: "ProcessFlowChart");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessFlowChart_Vendor_VendorCode",
                table: "ProcessFlowChart");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAuthority_Users_UserId",
                table: "UserAuthority");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Staff_StaffId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorContact_Vendor_VendorCode",
                table: "VendorContact");

            migrationBuilder.DropForeignKey(
                name: "FK_VendorInDirect_Vendor_VendorCode",
                table: "VendorInDirect");

            migrationBuilder.DropTable(
                name: "MfgQuoteSub");

            migrationBuilder.DropTable(
                name: "MfgQuote");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "TotalWorkingHours",
                table: "ShiftAllocation",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0),
                oldClrType: typeof(TimeSpan),
                oldType: "time",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ShiftName",
                table: "ShiftAllocation",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ShiftCode",
                table: "ShiftAllocation",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ModifiedBy",
                table: "ShiftAllocation",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "ShiftAllocation",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ShiftAllocation",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CompMaster_Item_ItemId",
                table: "CompMaster",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupingSub_Factors_Factors",
                table: "GroupingSub",
                column: "Factors",
                principalTable: "Factors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupingSub_Process_Processid",
                table: "GroupingSub",
                column: "Processid",
                principalTable: "Process",
                principalColumn: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_Item_RawMaterial_RmId",
                table: "Item",
                column: "RmId",
                principalTable: "RawMaterial",
                principalColumn: "RMId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSub_Customer_CustomerId",
                table: "ItemSub",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "CustId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSub_Vendor_VendorId",
                table: "ItemSub",
                column: "VendorId",
                principalTable: "Vendor",
                principalColumn: "VendorCode");

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessFlowChart_Machine_MachId",
                table: "ProcessFlowChart",
                column: "MachId",
                principalTable: "Machine",
                principalColumn: "MachineId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessFlowChart_RawMaterial_ScrapEndBit",
                table: "ProcessFlowChart",
                column: "ScrapEndBit",
                principalTable: "RawMaterial",
                principalColumn: "RMId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessFlowChart_Vendor_VendorCode",
                table: "ProcessFlowChart",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode");

            migrationBuilder.AddForeignKey(
                name: "FK_UserAuthority_Users_UserId",
                table: "UserAuthority",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Staff_StaffId",
                table: "Users",
                column: "StaffId",
                principalTable: "Staff",
                principalColumn: "StaffID");

            migrationBuilder.AddForeignKey(
                name: "FK_VendorContact_Vendor_VendorCode",
                table: "VendorContact",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode");

            migrationBuilder.AddForeignKey(
                name: "FK_VendorInDirect_Vendor_VendorCode",
                table: "VendorInDirect",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode");
        }
    }
}
