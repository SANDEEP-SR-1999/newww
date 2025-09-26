using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class SomeChangesInDbToMfgPo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PayTerm",
                table: "MfgPo",
                newName: "PayTerms");

            migrationBuilder.RenameColumn(
                name: "DelTerm",
                table: "MfgPo",
                newName: "DeliveryTerms");

            migrationBuilder.RenameColumn(
                name: "CreateDate",
                table: "MfgPo",
                newName: "CreatedDate");

            migrationBuilder.AddColumn<string>(
                name: "KindOfAttention",
                table: "MfgPo",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KindOfAttention",
                table: "MfgPo");

            migrationBuilder.RenameColumn(
                name: "PayTerms",
                table: "MfgPo",
                newName: "PayTerm");

            migrationBuilder.RenameColumn(
                name: "DeliveryTerms",
                table: "MfgPo",
                newName: "DelTerm");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "MfgPo",
                newName: "CreateDate");
        }
    }
}
