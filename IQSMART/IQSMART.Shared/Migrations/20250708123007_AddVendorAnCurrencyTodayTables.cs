using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddVendorAnCurrencyTodayTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vendor_State_StateId",
                table: "Vendor");

            migrationBuilder.DropIndex(
                name: "IX_Vendor_StateId",
                table: "Vendor");

            migrationBuilder.RenameColumn(
                name: "StateId",
                table: "Vendor",
                newName: "NoofEmployee");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Vendor",
                newName: "Location");

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenBalPndg",
                table: "Vendor",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenBal",
                table: "Vendor",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldPrecision: 18,
                oldScale: 3);

            migrationBuilder.AddColumn<string>(
                name: "AnyProdApprvl",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnyQualSysFoll",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompnyType",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CouldMeetQuantityReq",
                table: "Vendor",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAIMaintained",
                table: "Vendor",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FODMaintained",
                table: "Vendor",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionFacility",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MajorCust",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManintngDocs",
                table: "Vendor",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MfgFacility",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousYearTurnover",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProdMfg",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YearOfEstd",
                table: "Vendor",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CurrencyToday",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrId = table.Column<int>(type: "int", nullable: false),
                    CurrValueInRs = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrValueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrencyToday", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CurrencyToday_Currency_CurrId",
                        column: x => x.CurrId,
                        principalTable: "Currency",
                        principalColumn: "CurrId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VendorContact",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorContact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VendorContact_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode");
                });

            migrationBuilder.CreateTable(
                name: "VendorInDirect",
                columns: table => new
                {
                    AltVendorCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorCode = table.Column<int>(type: "int", nullable: true),
                    AltVendorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AltVendorAddr1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AltVendorAddr2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GSTNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    StateName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    PinCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    PANNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorInDirect", x => x.AltVendorCode);
                    table.ForeignKey(
                        name: "FK_VendorInDirect_Vendor_VendorCode",
                        column: x => x.VendorCode,
                        principalTable: "Vendor",
                        principalColumn: "VendorCode");
                });

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "ScreenCode", "ScreenName" },
                values: new object[] { 21, 21, "CurrencyToday" });

            migrationBuilder.InsertData(
                table: "UserRights",
                columns: new[] { "Id", "CanCreate", "CanDelete", "CanEdit", "CanView", "CreatedBy", "CreatedDate", "IsHide", "Remarks", "ScreenCode", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[] { 21, true, true, true, true, null, null, false, null, 19, null, null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Vendor_StateCode",
                table: "Vendor",
                column: "StateCode");

            migrationBuilder.CreateIndex(
                name: "IX_CurrencyToday_CurrId",
                table: "CurrencyToday",
                column: "CurrId");

            migrationBuilder.CreateIndex(
                name: "IX_VendorContact_VendorCode",
                table: "VendorContact",
                column: "VendorCode");

            migrationBuilder.CreateIndex(
                name: "IX_VendorInDirect_VendorCode",
                table: "VendorInDirect",
                column: "VendorCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Vendor_State_StateCode",
                table: "Vendor",
                column: "StateCode",
                principalTable: "State",
                principalColumn: "StateCode",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vendor_State_StateCode",
                table: "Vendor");

            migrationBuilder.DropTable(
                name: "CurrencyToday");

            migrationBuilder.DropTable(
                name: "VendorContact");

            migrationBuilder.DropTable(
                name: "VendorInDirect");

            migrationBuilder.DropIndex(
                name: "IX_Vendor_StateCode",
                table: "Vendor");

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "UserRights",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DropColumn(
                name: "AnyProdApprvl",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "AnyQualSysFoll",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "CompnyType",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "CouldMeetQuantityReq",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "FAIMaintained",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "FODMaintained",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "InspectionFacility",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "MajorCust",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "ManintngDocs",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "MfgFacility",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "PreviousYearTurnover",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "ProdMfg",
                table: "Vendor");

            migrationBuilder.DropColumn(
                name: "YearOfEstd",
                table: "Vendor");

            migrationBuilder.RenameColumn(
                name: "NoofEmployee",
                table: "Vendor",
                newName: "StateId");

            migrationBuilder.RenameColumn(
                name: "Location",
                table: "Vendor",
                newName: "City");

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenBalPndg",
                table: "Vendor",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenBal",
                table: "Vendor",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vendor_StateId",
                table: "Vendor",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vendor_State_StateId",
                table: "Vendor",
                column: "StateId",
                principalTable: "State",
                principalColumn: "StateCode",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
