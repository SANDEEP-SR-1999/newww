using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class makeExistingChangesToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StaffFamilyDetails_Staff_StaffID",
                table: "StaffFamilyDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StaffFamilyDetails",
                table: "StaffFamilyDetails");

            migrationBuilder.RenameTable(
                name: "StaffFamilyDetails",
                newName: "StaffFamilyDetail");

            migrationBuilder.RenameColumn(
                name: "TotalExp",
                table: "Staff",
                newName: "TotExp");

            migrationBuilder.RenameColumn(
                name: "ReleventExp",
                table: "Staff",
                newName: "RelExp");

            migrationBuilder.RenameColumn(
                name: "RelationName",
                table: "Staff",
                newName: "FatherHusbName");

            migrationBuilder.RenameColumn(
                name: "PresentAddress",
                table: "Staff",
                newName: "presentAddr");

            migrationBuilder.RenameColumn(
                name: "PermanentAddress",
                table: "Staff",
                newName: "permnentAddr");

            migrationBuilder.RenameColumn(
                name: "OtherDetails",
                table: "Staff",
                newName: "OtherDet");

            migrationBuilder.RenameColumn(
                name: "LanguagesWrite",
                table: "Staff",
                newName: "LWrite");

            migrationBuilder.RenameColumn(
                name: "LanguagesSpeak",
                table: "Staff",
                newName: "LSpeek");

            migrationBuilder.RenameColumn(
                name: "LanguagesRead",
                table: "Staff",
                newName: "LRead");

            migrationBuilder.RenameColumn(
                name: "ImgUrl",
                table: "Staff",
                newName: "Img");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Staff",
                newName: "Gmail");

            migrationBuilder.RenameIndex(
                name: "IX_StaffFamilyDetails_StaffID",
                table: "StaffFamilyDetail",
                newName: "IX_StaffFamilyDetail_StaffID");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "StaffId",
                table: "Users",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "RelationType",
                table: "Staff",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BioMetricId",
                table: "Staff",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<bool>(
                name: "IsUser",
                table: "Staff",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "StaffRefId",
                table: "Staff",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StaffFamilyDetail",
                table: "StaffFamilyDetail",
                column: "Slno");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "StaffId",
                value: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffFamilyDetail_Staff_StaffID",
                table: "StaffFamilyDetail",
                column: "StaffID",
                principalTable: "Staff",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StaffFamilyDetail_Staff_StaffID",
                table: "StaffFamilyDetail");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StaffFamilyDetail",
                table: "StaffFamilyDetail");

            migrationBuilder.DropColumn(
                name: "StaffId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsUser",
                table: "Staff");

            migrationBuilder.DropColumn(
                name: "StaffRefId",
                table: "Staff");

            migrationBuilder.RenameTable(
                name: "StaffFamilyDetail",
                newName: "StaffFamilyDetails");

            migrationBuilder.RenameColumn(
                name: "presentAddr",
                table: "Staff",
                newName: "PresentAddress");

            migrationBuilder.RenameColumn(
                name: "permnentAddr",
                table: "Staff",
                newName: "PermanentAddress");

            migrationBuilder.RenameColumn(
                name: "TotExp",
                table: "Staff",
                newName: "TotalExp");

            migrationBuilder.RenameColumn(
                name: "RelExp",
                table: "Staff",
                newName: "ReleventExp");

            migrationBuilder.RenameColumn(
                name: "OtherDet",
                table: "Staff",
                newName: "OtherDetails");

            migrationBuilder.RenameColumn(
                name: "LWrite",
                table: "Staff",
                newName: "LanguagesWrite");

            migrationBuilder.RenameColumn(
                name: "LSpeek",
                table: "Staff",
                newName: "LanguagesSpeak");

            migrationBuilder.RenameColumn(
                name: "LRead",
                table: "Staff",
                newName: "LanguagesRead");

            migrationBuilder.RenameColumn(
                name: "Img",
                table: "Staff",
                newName: "ImgUrl");

            migrationBuilder.RenameColumn(
                name: "Gmail",
                table: "Staff",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "FatherHusbName",
                table: "Staff",
                newName: "RelationName");

            migrationBuilder.RenameIndex(
                name: "IX_StaffFamilyDetail_StaffID",
                table: "StaffFamilyDetails",
                newName: "IX_StaffFamilyDetails_StaffID");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RelationType",
                table: "Staff",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "BioMetricId",
                table: "Staff",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StaffFamilyDetails",
                table: "StaffFamilyDetails",
                column: "Slno");

            migrationBuilder.AddForeignKey(
                name: "FK_StaffFamilyDetails_Staff_StaffID",
                table: "StaffFamilyDetails",
                column: "StaffID",
                principalTable: "Staff",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
