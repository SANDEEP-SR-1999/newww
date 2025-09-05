using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyLeaveRecordsToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Company_Currency_CurrencyCode",
                table: "Company");

            migrationBuilder.DropForeignKey(
                name: "FK_Company_State_StateCode",
                table: "Company");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Company",
                table: "Company");

            migrationBuilder.RenameTable(
                name: "Company",
                newName: "CompanyDetails");

            migrationBuilder.RenameIndex(
                name: "IX_Company_StateCode",
                table: "CompanyDetails",
                newName: "IX_CompanyDetails_StateCode");

            migrationBuilder.RenameIndex(
                name: "IX_Company_CurrencyCode",
                table: "CompanyDetails",
                newName: "IX_CompanyDetails_CurrencyCode");

            migrationBuilder.AddColumn<int>(
                name: "LeaveApplicationLeaveAppID",
                table: "Staff",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyDetails",
                table: "CompanyDetails",
                column: "CompanyId");

            migrationBuilder.CreateTable(
                name: "DailyLeaveRecord",
                columns: table => new
                {
                    DailyLeaveRecordID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsWeekend = table.Column<bool>(type: "bit", nullable: false),
                    DayType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LeaveApplicationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyLeaveRecord", x => x.DailyLeaveRecordID);
                    table.ForeignKey(
                        name: "FK_DailyLeaveRecord_LeaveApplication_LeaveApplicationID",
                        column: x => x.LeaveApplicationID,
                        principalTable: "LeaveApplication",
                        principalColumn: "LeaveAppID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Staff_LeaveApplicationLeaveAppID",
                table: "Staff",
                column: "LeaveApplicationLeaveAppID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyLeaveRecord_LeaveApplicationID",
                table: "DailyLeaveRecord",
                column: "LeaveApplicationID");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyDetails_Currency_CurrencyCode",
                table: "CompanyDetails",
                column: "CurrencyCode",
                principalTable: "Currency",
                principalColumn: "CurrId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyDetails_State_StateCode",
                table: "CompanyDetails",
                column: "StateCode",
                principalTable: "State",
                principalColumn: "StateCode",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_LeaveApplication_LeaveApplicationLeaveAppID",
                table: "Staff",
                column: "LeaveApplicationLeaveAppID",
                principalTable: "LeaveApplication",
                principalColumn: "LeaveAppID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyDetails_Currency_CurrencyCode",
                table: "CompanyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyDetails_State_StateCode",
                table: "CompanyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_LeaveApplication_LeaveApplicationLeaveAppID",
                table: "Staff");

            migrationBuilder.DropTable(
                name: "DailyLeaveRecord");

            migrationBuilder.DropIndex(
                name: "IX_Staff_LeaveApplicationLeaveAppID",
                table: "Staff");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyDetails",
                table: "CompanyDetails");

            migrationBuilder.DropColumn(
                name: "LeaveApplicationLeaveAppID",
                table: "Staff");

            migrationBuilder.RenameTable(
                name: "CompanyDetails",
                newName: "Company");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyDetails_StateCode",
                table: "Company",
                newName: "IX_Company_StateCode");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyDetails_CurrencyCode",
                table: "Company",
                newName: "IX_Company_CurrencyCode");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Company",
                table: "Company",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Company_Currency_CurrencyCode",
                table: "Company",
                column: "CurrencyCode",
                principalTable: "Currency",
                principalColumn: "CurrId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Company_State_StateCode",
                table: "Company",
                column: "StateCode",
                principalTable: "State",
                principalColumn: "StateCode",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
