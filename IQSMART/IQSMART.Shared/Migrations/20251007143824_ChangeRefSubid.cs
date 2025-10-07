using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRefSubid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RefID",
                table: "StoreAdd",
                newName: "SubItemRefID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubItemRefID",
                table: "StoreAdd",
                newName: "RefID");
        }
    }
}
