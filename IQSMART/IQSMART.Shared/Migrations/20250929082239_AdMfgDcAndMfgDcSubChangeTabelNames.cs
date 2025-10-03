using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AdMfgDcAndMfgDcSubChangeTabelNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "FK_MfgDcInvSub_CostCenter_CostId",
                table: "MfgDcInvSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInvSub_Item_ItemId",
                table: "MfgDcInvSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInvSub_MfgDcInv_DcId",
                table: "MfgDcInvSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcInvSub_MfgPo_RefPoId",
                table: "MfgDcInvSub");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MfgDcInvSub",
                table: "MfgDcInvSub");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MfgDcInv",
                table: "MfgDcInv");

            migrationBuilder.RenameTable(
                name: "MfgDcInvSub",
                newName: "MfgDcSub");

            migrationBuilder.RenameTable(
                name: "MfgDcInv",
                newName: "MfgDc");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInvSub_RefPoId",
                table: "MfgDcSub",
                newName: "IX_MfgDcSub_RefPoId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInvSub_ItemId",
                table: "MfgDcSub",
                newName: "IX_MfgDcSub_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInvSub_DcId",
                table: "MfgDcSub",
                newName: "IX_MfgDcSub_DcId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInvSub_CostId",
                table: "MfgDcSub",
                newName: "IX_MfgDcSub_CostId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInv_VendorCode",
                table: "MfgDc",
                newName: "IX_MfgDc_VendorCode");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInv_ShippingId",
                table: "MfgDc",
                newName: "IX_MfgDc_ShippingId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInv_IssueStoreId",
                table: "MfgDc",
                newName: "IX_MfgDc_IssueStoreId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcInv_CustId",
                table: "MfgDc",
                newName: "IX_MfgDc_CustId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MfgDcSub",
                table: "MfgDcSub",
                column: "DcSubId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MfgDc",
                table: "MfgDc",
                column: "DcId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDc_CustomerIndirect_ShippingId",
                table: "MfgDc",
                column: "ShippingId",
                principalTable: "CustomerIndirect",
                principalColumn: "AltCustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDc_Customer_CustId",
                table: "MfgDc",
                column: "CustId",
                principalTable: "Customer",
                principalColumn: "CustId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDc_Stores_IssueStoreId",
                table: "MfgDc",
                column: "IssueStoreId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDc_Vendor_VendorCode",
                table: "MfgDc",
                column: "VendorCode",
                principalTable: "Vendor",
                principalColumn: "VendorCode",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_CostCenter_CostId",
                table: "MfgDcSub",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_Item_ItemId",
                table: "MfgDcSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_MfgDc_DcId",
                table: "MfgDcSub",
                column: "DcId",
                principalTable: "MfgDc",
                principalColumn: "DcId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoId",
                table: "MfgDcSub",
                column: "RefPoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgDc_CustomerIndirect_ShippingId",
                table: "MfgDc");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDc_Customer_CustId",
                table: "MfgDc");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDc_Stores_IssueStoreId",
                table: "MfgDc");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDc_Vendor_VendorCode",
                table: "MfgDc");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_CostCenter_CostId",
                table: "MfgDcSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_Item_ItemId",
                table: "MfgDcSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_MfgDc_DcId",
                table: "MfgDcSub");

            migrationBuilder.DropForeignKey(
                name: "FK_MfgDcSub_MfgPo_RefPoId",
                table: "MfgDcSub");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MfgDcSub",
                table: "MfgDcSub");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MfgDc",
                table: "MfgDc");

            migrationBuilder.RenameTable(
                name: "MfgDcSub",
                newName: "MfgDcInvSub");

            migrationBuilder.RenameTable(
                name: "MfgDc",
                newName: "MfgDcInv");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcSub_RefPoId",
                table: "MfgDcInvSub",
                newName: "IX_MfgDcInvSub_RefPoId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcSub_ItemId",
                table: "MfgDcInvSub",
                newName: "IX_MfgDcInvSub_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcSub_DcId",
                table: "MfgDcInvSub",
                newName: "IX_MfgDcInvSub_DcId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDcSub_CostId",
                table: "MfgDcInvSub",
                newName: "IX_MfgDcInvSub_CostId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDc_VendorCode",
                table: "MfgDcInv",
                newName: "IX_MfgDcInv_VendorCode");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDc_ShippingId",
                table: "MfgDcInv",
                newName: "IX_MfgDcInv_ShippingId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDc_IssueStoreId",
                table: "MfgDcInv",
                newName: "IX_MfgDcInv_IssueStoreId");

            migrationBuilder.RenameIndex(
                name: "IX_MfgDc_CustId",
                table: "MfgDcInv",
                newName: "IX_MfgDcInv_CustId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MfgDcInvSub",
                table: "MfgDcInvSub",
                column: "DcSubId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MfgDcInv",
                table: "MfgDcInv",
                column: "DcId");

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
                name: "FK_MfgDcInvSub_CostCenter_CostId",
                table: "MfgDcInvSub",
                column: "CostId",
                principalTable: "CostCenter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MfgDcInvSub_Item_ItemId",
                table: "MfgDcInvSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);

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
    }
}
