using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddSomeMoreFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SgstRate",
                table: "MfgQuoteSub",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "SgstAmount",
                table: "MfgQuoteSub",
                newName: "LineSgstAmount");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "MfgQuoteSub",
                newName: "LineSGSTRate");

            migrationBuilder.RenameColumn(
                name: "IGSTRate",
                table: "MfgQuoteSub",
                newName: "LineIGSTRate");

            migrationBuilder.RenameColumn(
                name: "IGSTAmount",
                table: "MfgQuoteSub",
                newName: "LineIGSTAmount");

            migrationBuilder.RenameColumn(
                name: "GrossAmount",
                table: "MfgQuoteSub",
                newName: "LineGross");

            migrationBuilder.RenameColumn(
                name: "DiscountPercent",
                table: "MfgQuoteSub",
                newName: "LineDiscountPercent");

            migrationBuilder.RenameColumn(
                name: "DiscountAmount",
                table: "MfgQuoteSub",
                newName: "LineDiscountAmount");

            migrationBuilder.RenameColumn(
                name: "CgstRate",
                table: "MfgQuoteSub",
                newName: "LineCgstAmount");

            migrationBuilder.RenameColumn(
                name: "CgstAmount",
                table: "MfgQuoteSub",
                newName: "LineCGSTRate");

            migrationBuilder.RenameColumn(
                name: "BasicAmount",
                table: "MfgQuoteSub",
                newName: "LineBasicAmount");

            migrationBuilder.RenameColumn(
                name: "TotalDiscount",
                table: "MfgQuote",
                newName: "TCSPercent");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPercent",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InsurancePercent",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PackingPercent",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TCSAmount",
                table: "MfgQuote",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "TCSAmtorPer",
                table: "MfgQuote",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "DiscountPercent",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "InsurancePercent",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "PackingPercent",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "TCSAmount",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "TCSAmtorPer",
                table: "MfgQuote");

            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "MfgQuoteSub",
                newName: "SgstRate");

            migrationBuilder.RenameColumn(
                name: "LineSgstAmount",
                table: "MfgQuoteSub",
                newName: "SgstAmount");

            migrationBuilder.RenameColumn(
                name: "LineSGSTRate",
                table: "MfgQuoteSub",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "LineIGSTRate",
                table: "MfgQuoteSub",
                newName: "IGSTRate");

            migrationBuilder.RenameColumn(
                name: "LineIGSTAmount",
                table: "MfgQuoteSub",
                newName: "IGSTAmount");

            migrationBuilder.RenameColumn(
                name: "LineGross",
                table: "MfgQuoteSub",
                newName: "GrossAmount");

            migrationBuilder.RenameColumn(
                name: "LineDiscountPercent",
                table: "MfgQuoteSub",
                newName: "DiscountPercent");

            migrationBuilder.RenameColumn(
                name: "LineDiscountAmount",
                table: "MfgQuoteSub",
                newName: "DiscountAmount");

            migrationBuilder.RenameColumn(
                name: "LineCgstAmount",
                table: "MfgQuoteSub",
                newName: "CgstRate");

            migrationBuilder.RenameColumn(
                name: "LineCGSTRate",
                table: "MfgQuoteSub",
                newName: "CgstAmount");

            migrationBuilder.RenameColumn(
                name: "LineBasicAmount",
                table: "MfgQuoteSub",
                newName: "BasicAmount");

            migrationBuilder.RenameColumn(
                name: "TCSPercent",
                table: "MfgQuote",
                newName: "TotalDiscount");
        }
    }
}
