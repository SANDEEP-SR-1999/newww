using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations.ApplicationDb
{
    /// <inheritdoc />
    public partial class addBandetailSomMoreFieldsToCompany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankAddress",
                table: "Company",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankCity",
                table: "Company",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankState",
                table: "Company",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAddress",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "BankCity",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "BankState",
                table: "Company");
        }
    }
}
