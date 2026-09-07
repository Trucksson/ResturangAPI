using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturangAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddBildUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BildUrl",
                table: "MenuItems",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 999,
                column: "PasswordHash",
                value: "$2a$11$YY7ka1Nc4h4Wym8AA3zfR.EmuAAwYcBjasdt4pdbEEAEAuXCtsvEG");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BildUrl",
                table: "MenuItems");

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 999,
                column: "PasswordHash",
                value: "$2a$11$8CS8cJExNvqWjFvaT5WxeOHqr1XaVfeW.KruIMy8zV7itVHYcnH/G");
        }
    }
}
