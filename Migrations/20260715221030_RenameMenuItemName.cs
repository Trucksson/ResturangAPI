using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturangAPI.Migrations
{
    /// <inheritdoc />
    public partial class RenameMenuItemName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MenuItemName",
                table: "MenuItems",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "MenuItems",
                newName: "MenuItemName");
        }
    }
}
