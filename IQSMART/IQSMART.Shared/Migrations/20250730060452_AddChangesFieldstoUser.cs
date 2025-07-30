using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddChangesFieldstoUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_State_StateCode",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_StateCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "StateCode",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "EmailServerPort",
                table: "Users",
                newName: "StateCodesCsv");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StateCodesCsv",
                table: "Users",
                newName: "EmailServerPort");

            migrationBuilder.AddColumn<int>(
                name: "StateCode",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "StateCode",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Users_StateCode",
                table: "Users",
                column: "StateCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_State_StateCode",
                table: "Users",
                column: "StateCode",
                principalTable: "State",
                principalColumn: "StateCode");
        }
    }
}
