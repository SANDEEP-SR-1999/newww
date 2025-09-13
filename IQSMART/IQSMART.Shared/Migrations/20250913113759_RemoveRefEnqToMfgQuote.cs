using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRefEnqToMfgQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefEnqDate",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "RefEnqNo",
                table: "MfgQuote");

            migrationBuilder.AddColumn<int>(
                name: "RefEnqSubId",
                table: "MfgQuoteSub",
                type: "int",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MfgQuoteSub_EnquirySalesSub_RefEnqSubId",
                table: "MfgQuoteSub");

            migrationBuilder.DropIndex(
                name: "IX_MfgQuoteSub_RefEnqSubId",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "RefEnqSubId",
                table: "MfgQuoteSub");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefEnqDate",
                table: "MfgQuote",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefEnqNo",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
