using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations.ApplicationDb
{
    /// <inheritdoc />
    public partial class changesMadeinComapany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "State",
                table: "Company",
                newName: "StateName");

            migrationBuilder.AlterColumn<string>(
                name: "ZipCode",
                table: "Company",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "CurrencyCode",
                table: "Company",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BillingAddress",
                table: "Company",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Company_CurrencyCode",
                table: "Company",
                column: "CurrencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Company_StateCode",
                table: "Company",
                column: "StateCode");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Company_Currency_CurrencyCode",
                table: "Company");

            migrationBuilder.DropForeignKey(
                name: "FK_Company_State_StateCode",
                table: "Company");

            migrationBuilder.DropIndex(
                name: "IX_Company_CurrencyCode",
                table: "Company");

            migrationBuilder.DropIndex(
                name: "IX_Company_StateCode",
                table: "Company");

            migrationBuilder.RenameColumn(
                name: "StateName",
                table: "Company",
                newName: "State");

            migrationBuilder.AlterColumn<string>(
                name: "ZipCode",
                table: "Company",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CurrencyCode",
                table: "Company",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "BillingAddress",
                table: "Company",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);
        }
    }
}
