using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddStoreMaptabelToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StoreMap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ScreenName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreMap", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoreMap_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 44, 44, "Store Map" });

            migrationBuilder.InsertData(
                table: "StoreMap",
                columns: new[] { "Id", "FormName", "ScreenName", "SlNo", "StoreId" },
                values: new object[,]
                {
                    { 1, "GRNForm", "GRN - Purchase", 1, 1 },
                    { 2, "SCNQualityForm", "Store Credit Note - Quality", 2, 1 },
                    { 3, "PMIssueForm", "Produced Material - Issue", 3, 1 },
                    { 4, "PMReturnForm", "Produced Material - Return", 4, 1 },
                    { 5, "SCNProductionForm", "Store Credit Note - Production", 5, 1 },
                    { 6, "SalesDCForm", "Sales DC Outwards - Manufacturing", 6, 1 },
                    { 7, "LabourDCInForm", "Labour DC Inwards", 7, 1 },
                    { 8, "LabourDCOutForm", "Labour DC Outwards", 8, 1 },
                    { 9, "SubContractDCForm", "SubContract DC Outwards", 9, 1 },
                    { 10, "SubConGRNForm", "SubCon GRN", 10, 1 },
                    { 11, "SubConSCNForm", "SubCon Store Credit Note", 11, 1 },
                    { 12, "SCNGeneralForm", "Store Credit Note - General", 12, 1 },
                    { 13, "MaterialIssueForm", "Material Issue Note", 13, 1 },
                    { 14, "ToolCribForm", "Tool Crib", 14, 1 },
                    { 15, "InterStoreTransferForm", "Inter Store Transfer", 15, 1 },
                    { 16, "RejectionSalesForm", "Rejections - Sales Manufacturing", 16, 1 },
                    { 17, "RejectionLabourForm", "Rejections - Labour Sales", 17, 1 },
                    { 18, "ToolCribIssueForm", "Tool Crib Issue Note", 18, 1 },
                    { 19, "ToolCribReturnForm", "Tool Crib Return Note", 19, 1 },
                    { 20, "PurchaseReqForm", "Purchase Requisition", 20, 1 },
                    { 21, "SCNLabourForm", "Store Credit Note - Labour", 21, 1 },
                    { 22, "PMIssueAssyForm", "Produced Material Issue (IWO) Assy", 22, 1 },
                    { 23, "PMReturnAssyForm", "Produced Material Return (GRN) Assy", 23, 1 },
                    { 24, "SCNProductionAssyForm", "Store Credit Note - Production (GRN) Assy", 24, 1 },
                    { 25, "ProdLogIssueForm", "Production Log Issue Store", 25, 1 },
                    { 26, "ProdLogReturnForm", "Production Log Return Store", 26, 1 }
                });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 44, true, true, true, true, null, null, false, null, 44, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_StoreMap_StoreId",
                table: "StoreMap",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StoreMap");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 44);
        }
    }
}
