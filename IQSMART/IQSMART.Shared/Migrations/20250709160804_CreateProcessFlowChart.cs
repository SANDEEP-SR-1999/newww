using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class CreateProcessFlowChart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProcessFlowChart",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    ProcId = table.Column<int>(type: "int", nullable: false),
                    RmWt = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CompWt = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ScrapWt = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ScrapEndBit = table.Column<int>(type: "int", nullable: true),
                    MachId = table.Column<int>(type: "int", nullable: false),
                    VendorCode = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Program = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CycleTime = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SettingTime = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BOM = table.Column<bool>(type: "bit", nullable: false),
                    Inspection = table.Column<bool>(type: "bit", nullable: false),
                    ProcessSkip = table.Column<bool>(type: "bit", nullable: false),
                    FRCId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessFlowChart", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessFlowChart_Grouping_FRCId",
                        column: x => x.FRCId,
                        principalTable: "Grouping",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessFlowChart_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessFlowChart_Machine_MachId",
                        column: x => x.MachId,
                        principalTable: "Machine",
                        principalColumn: "MachineId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessFlowChart_Process_ProcId",
                        column: x => x.ProcId,
                        principalTable: "Process",
                        principalColumn: "ProcessId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessFlowChart_RawMaterial_ScrapEndBit",
                        column: x => x.ScrapEndBit,
                        principalTable: "RawMaterial",
                        principalColumn: "RMId");
                    table.ForeignKey(
                        name: "FK_ProcessFlowChart_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowChart_FRCId",
                table: "ProcessFlowChart",
                column: "FRCId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowChart_ItemId",
                table: "ProcessFlowChart",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowChart_MachId",
                table: "ProcessFlowChart",
                column: "MachId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowChart_ProcId",
                table: "ProcessFlowChart",
                column: "ProcId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowChart_ScrapEndBit",
                table: "ProcessFlowChart",
                column: "ScrapEndBit");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlowChart_VendorCode",
                table: "ProcessFlowChart",
                column: "VendorCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcessFlowChart");
        }
    }
}
