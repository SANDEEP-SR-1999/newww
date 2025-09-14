using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class EnqSalesandSub1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgQuoteSub_EnquirySalesSub_RefEnqSubId",
                table: "MfgQuoteSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgQuoteSub_RefEnqSubId",
                table: "MfgQuoteSub");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_MfgQuoteSub_RefEnqSubId",
                table: "MfgQuoteSub",
                column: "RefEnqSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_MfgQuoteSub_EnquirySalesSub_RefEnqSubId",
                table: "MfgQuoteSub",
                column: "RefEnqSubId",
                principalTable: "EnquirySalesSub",
                principalColumn: "EnquirySubId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
