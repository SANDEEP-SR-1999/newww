using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddStockIssueTrackToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockIssueTrack",
                columns: table => new
                {
                    IssueTrackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueId = table.Column<int>(type: "int", nullable: false),
                    AddId = table.Column<int>(type: "int", nullable: false),
                    UsedQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockIssueTrack", x => x.IssueTrackId);
                    table.ForeignKey(
                        name: "FK_StockIssueTrack_StockAdd_AddId",
                        column: x => x.AddId,
                        principalTable: "StockAdd",
                        principalColumn: "AddId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockIssueTrack_StockIssue_IssueId",
                        column: x => x.IssueId,
                        principalTable: "StockIssue",
                        principalColumn: "IssueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockIssueTrack_AddId",
                table: "StockIssueTrack",
                column: "AddId");

            migrationBuilder.CreateIndex(
                name: "IX_StockIssueTrack_IssueId",
                table: "StockIssueTrack",
                column: "IssueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockIssueTrack");
        }
    }
}
