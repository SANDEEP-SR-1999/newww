using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AdMfgDcAndMfgDcSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInv_CustomerIndirect_AltCustId",
                table: "MfgDcInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInv_Customer_CustId",
                table: "MfgDcInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInvSub_MfgDcInv_DcInvId",
                table: "MfgDcInvSub");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "MfgDcInvSub");

            migrationBuilder.DropColumn(
                name: "PoDate",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "PoNo",
                table: "MfgDcInv");

            migrationBuilder.RenameColumn(
                name: "PoBalQty",
                table: "MfgDcInvSub",
                newName: "BalQty");

            migrationBuilder.RenameColumn(
                name: "DcInvId",
                table: "MfgDcInvSub",
                newName: "DcId");

            migrationBuilder.RenameColumn(
                name: "DcInvSubId",
                table: "MfgDcInvSub",
                newName: "DcSubId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInvSub_DcInvId",
                table: "MfgDcInvSub",
                newName: "IX_MfgDcInvSub_DcId");

            migrationBuilder.RenameColumn(
                name: "ModeOfTrasnport",
                table: "MfgDcInv",
                newName: "ModeofTrasnport");

            migrationBuilder.RenameColumn(
                name: "eSugamNo",
                table: "MfgDcInv",
                newName: "SubSuppType");

            migrationBuilder.RenameColumn(
                name: "eSugamDate",
                table: "MfgDcInv",
                newName: "EwayBillDate");

            migrationBuilder.RenameColumn(
                name: "WithoutPoDc",
                table: "MfgDcInv",
                newName: "IsWithoutPoDc");

            migrationBuilder.RenameColumn(
                name: "SubSupplyType",
                table: "MfgDcInv",
                newName: "RefGRNNo");

            migrationBuilder.RenameColumn(
                name: "StoreId",
                table: "MfgDcInv",
                newName: "EwayBillNo");

            migrationBuilder.RenameColumn(
                name: "DcDateT",
                table: "MfgDcInv",
                newName: "DcDateNow");

            migrationBuilder.RenameColumn(
                name: "AltCustId",
                table: "MfgDcInv",
                newName: "VendorCode");

            migrationBuilder.RenameColumn(
                name: "DcInvId",
                table: "MfgDcInv",
                newName: "DcId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInv_AltCustId",
                table: "MfgDcInv",
                newName: "IX_MfgDcInv_VendorCode");

            migrationBuilder.AlterColumn<int>(
                name: "RefPoId",
                table: "MfgDcInvSub",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "TransTo",
                table: "MfgDcInv",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransFrom",
                table: "MfgDcInv",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModeofTrasnport",
                table: "MfgDcInv",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CustId",
                table: "MfgDcInv",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsPurchaseReturn",
                table: "MfgDcInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSameAsShipping",
                table: "MfgDcInv",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "IssueStoreId",
                table: "MfgDcInv",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RefGRNId",
                table: "MfgDcInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShippingId",
                table: "MfgDcInv",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransDocNo",
                table: "MfgDcInv",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransId",
                table: "MfgDcInv",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransName",
                table: "MfgDcInv",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInvSub_RefPoId",
                table: "MfgDcInvSub",
                column: "RefPoId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInv_IssueStoreId",
                table: "MfgDcInv",
                column: "IssueStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_MfgDcInv_ShippingId",
                table: "MfgDcInv",
                column: "ShippingId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInv_CustomerIndirect_ShippingId",
                table: "MfgDcInv",
                column: "ShippingId",
                principalTable: "CustomerIndirect",
                principalColumn: "AltCustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInv_Customer_CustId",
                table: "MfgDcInv",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInv_Stores_IssueStoreId",
                table: "MfgDcInv",
                column: "IssueStoreId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInv_Vendor_VendorCode",
                table: "MfgDcInv",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInvSub_MfgDcInv_DcId",
                table: "MfgDcInvSub",
                column: "DcId",
                principalTable: "MfgDcInv",
                principalColumn: "DcId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInvSub_MfgPo_RefPoId",
                table: "MfgDcInvSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInv_CustomerIndirect_ShippingId",
                table: "MfgDcInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInv_Customer_CustId",
                table: "MfgDcInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInv_Stores_IssueStoreId",
                table: "MfgDcInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInv_Vendor_VendorCode",
                table: "MfgDcInv");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInvSub_MfgDcInv_DcId",
                table: "MfgDcInvSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInvSub_MfgPo_RefPoId",
                table: "MfgDcInvSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgDcInvSub_RefPoId",
                table: "MfgDcInvSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgDcInv_IssueStoreId",
                table: "MfgDcInv");

            migrationBuilder.DropIndex(
                name: "IX_MfgDcInv_ShippingId",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "IsPurchaseReturn",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "IsSameAsShipping",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "IssueStoreId",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "RefGRNId",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "ShippingId",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "TransDocNo",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "TransId",
                table: "MfgDcInv");

            migrationBuilder.DropColumn(
                name: "TransName",
                table: "MfgDcInv");

            migrationBuilder.RenameColumn(
                name: "DcId",
                table: "MfgDcInvSub",
                newName: "DcInvId");

            migrationBuilder.RenameColumn(
                name: "BalQty",
                table: "MfgDcInvSub",
                newName: "PoBalQty");

            migrationBuilder.RenameColumn(
                name: "DcSubId",
                table: "MfgDcInvSub",
                newName: "DcInvSubId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInvSub_DcId",
                table: "MfgDcInvSub",
                newName: "IX_MfgDcInvSub_DcInvId");

            migrationBuilder.RenameColumn(
                name: "ModeofTrasnport",
                table: "MfgDcInv",
                newName: "ModeOfTrasnport");

            migrationBuilder.RenameColumn(
                name: "VendorCode",
                table: "MfgDcInv",
                newName: "AltCustId");

            migrationBuilder.RenameColumn(
                name: "SubSuppType",
                table: "MfgDcInv",
                newName: "eSugamNo");

            migrationBuilder.RenameColumn(
                name: "RefGRNNo",
                table: "MfgDcInv",
                newName: "SubSupplyType");

            migrationBuilder.RenameColumn(
                name: "IsWithoutPoDc",
                table: "MfgDcInv",
                newName: "WithoutPoDc");

            migrationBuilder.RenameColumn(
                name: "EwayBillNo",
                table: "MfgDcInv",
                newName: "StoreId");

            migrationBuilder.RenameColumn(
                name: "EwayBillDate",
                table: "MfgDcInv",
                newName: "eSugamDate");

            migrationBuilder.RenameColumn(
                name: "DcDateNow",
                table: "MfgDcInv",
                newName: "DcDateT");

            migrationBuilder.RenameColumn(
                name: "DcId",
                table: "MfgDcInv",
                newName: "DcInvId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInv_VendorCode",
                table: "MfgDcInv",
                newName: "IX_MfgDcInv_AltCustId");

            migrationBuilder.AlterColumn<int>(
                name: "RefPoId",
                table: "MfgDcInvSub",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "MfgDcInvSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransTo",
                table: "MfgDcInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TransFrom",
                table: "MfgDcInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ModeOfTrasnport",
                table: "MfgDcInv",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CustId",
                table: "MfgDcInv",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PoDate",
                table: "MfgDcInv",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PoNo",
                table: "MfgDcInv",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInv_CustomerIndirect_AltCustId",
                table: "MfgDcInv",
                column: "AltCustId",
                principalTable: "CustomerIndirect",
                principalColumn: "AltCustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInv_Customer_CustId",
                table: "MfgDcInv",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInvSub_MfgDcInv_DcInvId",
                table: "MfgDcInvSub",
                column: "DcInvId",
                principalTable: "MfgDcInv",
                principalColumn: "DcInvId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
