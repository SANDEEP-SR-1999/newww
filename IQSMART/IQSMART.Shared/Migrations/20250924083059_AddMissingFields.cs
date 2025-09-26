using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RefQuoteDate",
                table: "MfgPoSub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefQuoteNo",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RefQuoteSubId",
                table: "MfgPoSub",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefQuoteDate",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "RefQuoteNo",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "RefQuoteSubId",
                table: "MfgPoSub");
        }
    }
}
