using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations.ApplicationDb
{
    /// <inheritdoc />
    public partial class AddSomeMoreFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountType",
                table: "Company",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AlternateEmail",
                table: "Company",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankAccountNumber",
                table: "Company",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankBranch",
                table: "Company",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "Company",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                table: "Company",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomsRegistrationNumber",
                table: "Company",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ESIRegistrationNumber",
                table: "Company",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExciseRegistrationNumber",
                table: "Company",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IFSCCode",
                table: "Company",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MICRCode",
                table: "Company",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PFRegistrationNumber",
                table: "Company",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SEZRegistrationNumber",
                table: "Company",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SWIFTCode",
                table: "Company",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShopEstablishmentNumber",
                table: "Company",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UdyamNumber",
                table: "Company",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountType",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "AlternateEmail",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "BankAccountNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "BankBranch",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "CustomsRegistrationNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "ESIRegistrationNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "ExciseRegistrationNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "IFSCCode",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "MICRCode",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "PFRegistrationNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "SEZRegistrationNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "SWIFTCode",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "ShopEstablishmentNumber",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "UdyamNumber",
                table: "Company");
        }
    }
}
