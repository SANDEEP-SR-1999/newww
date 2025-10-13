using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MissingUpdatesonMaterialIssueNotAndSCNGen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SubItemRefID",
                table: "StockAdd",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RefNo",
                table: "StockAdd",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "RefDate",
                table: "StockAdd",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "MaterialIssNote",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SCNGen_SubAssyId",
                table: "SCNGen",
                column: "SubAssyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_SubAssyId",
                table: "MaterialIssNote",
                column: "SubAssyId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssNote_Item_SubAssyId",
                table: "MaterialIssNote",
                column: "SubAssyId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SCNGen_Item_SubAssyId",
                table: "SCNGen",
                column: "SubAssyId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssNote_Item_SubAssyId",
                table: "MaterialIssNote");

            migrationBuilder.DropForeignKey(
                name: "FK_SCNGen_Item_SubAssyId",
                table: "SCNGen");

            migrationBuilder.DropIndex(
                name: "IX_SCNGen_SubAssyId",
                table: "SCNGen");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssNote_SubAssyId",
                table: "MaterialIssNote");

            migrationBuilder.AlterColumn<int>(
                name: "SubItemRefID",
                table: "StockAdd",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "RefNo",
                table: "StockAdd",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RefDate",
                table: "StockAdd",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "MaterialIssNote",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
