using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class userAuthorityAddSomeMoreFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLabourSCN",
                table: "UserAuthority",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsLabourSCNLevel",
                table: "UserAuthority",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMfgQuote",
                table: "UserAuthority",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsMfgQuoteLevel",
                table: "UserAuthority",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsProdAssySCN",
                table: "UserAuthority",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsProdAssySCNLevel",
                table: "UserAuthority",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsProdCompSCN",
                table: "UserAuthority",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsProdCompSCNLevel",
                table: "UserAuthority",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPurchSCN",
                table: "UserAuthority",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsPurchSCNLevel",
                table: "UserAuthority",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSubConSCN",
                table: "UserAuthority",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsSubConSCNLevel",
                table: "UserAuthority",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLabourSCN",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsLabourSCNLevel",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsMfgQuote",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsMfgQuoteLevel",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsProdAssySCN",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsProdAssySCNLevel",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsProdCompSCN",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsProdCompSCNLevel",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsPurchSCN",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsPurchSCNLevel",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsSubConSCN",
                table: "UserAuthority");

            migrationBuilder.DropColumn(
                name: "IsSubConSCNLevel",
                table: "UserAuthority");
        }
    }
}
