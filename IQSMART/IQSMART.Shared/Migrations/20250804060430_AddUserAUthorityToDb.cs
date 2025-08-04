using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAUthorityToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserAuthority",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IsPR = table.Column<bool>(type: "bit", nullable: false),
                    IsPRLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPO = table.Column<bool>(type: "bit", nullable: false),
                    IsPOLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsLeave = table.Column<bool>(type: "bit", nullable: false),
                    IsLeaveLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRc = table.Column<bool>(type: "bit", nullable: false),
                    IsRcLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAuthority", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAuthority_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 1,
                column: "Required",
                value: true);

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 2,
                column: "Required",
                value: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAuthority_UserId",
                table: "UserAuthority",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserAuthority");

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 1,
                column: "Required",
                value: false);

            migrationBuilder.UpdateData(
                table: "ScreenManagements",
                keyColumn: "Id",
                keyValue: 2,
                column: "Required",
                value: false);
        }
    }
}
