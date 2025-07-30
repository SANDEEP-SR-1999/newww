using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffTabletoDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    StaffID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BioMetricId = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    StaffName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DOJ = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PhoneNo = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PresentAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PermanentAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    RelationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RelationName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Reporting = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    LanguagesRead = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LanguagesWrite = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LanguagesSpeak = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TotalExp = table.Column<float>(type: "real", nullable: false),
                    ReleventExp = table.Column<float>(type: "real", nullable: false),
                    Critieria = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    WorkingHrs = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    GraceHrs = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OtCount = table.Column<bool>(type: "bit", nullable: false),
                    Height = table.Column<float>(type: "real", nullable: false),
                    BloodGroup = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OtherDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImgUrl = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    UANNo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Aadhaar = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    PAN = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ESICodeNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PFCodeNo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AccNo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    IFSC = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BranchName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    BankAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    BankState = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.StaffID);
                });

            migrationBuilder.CreateTable(
                name: "StaffEducation",
                columns: table => new
                {
                    Slno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    Degree = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Institution = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FromYear = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ToYear = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffEducation", x => x.Slno);
                    table.ForeignKey(
                        name: "FK_StaffEducation_Staff_StaffID",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StaffEmergency",
                columns: table => new
                {
                    SlNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Relation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Landline = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffEmergency", x => x.SlNo);
                    table.ForeignKey(
                        name: "FK_StaffEmergency_Staff_StaffID",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StaffFamilyDetails",
                columns: table => new
                {
                    Slno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Relation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Landline = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Mobno = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffFamilyDetails", x => x.Slno);
                    table.ForeignKey(
                        name: "FK_StaffFamilyDetails_Staff_StaffID",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 27, 27, "Staff" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 27, true, true, true, true, null, null, false, null, 27, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_StaffEducation_StaffID",
                table: "StaffEducation",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_StaffEmergency_StaffID",
                table: "StaffEmergency",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_StaffFamilyDetails_StaffID",
                table: "StaffFamilyDetails",
                column: "StaffID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaffEducation");

            migrationBuilder.DropTable(
                name: "StaffEmergency");

            migrationBuilder.DropTable(
                name: "StaffFamilyDetails");

            migrationBuilder.DropTable(
                name: "Staff");

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 27);
        }
    }
}
