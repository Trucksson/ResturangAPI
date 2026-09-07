using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturangAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "PasswordHash", "Username" },
                values: new object[] { 999, "$2a$11$8CS8cJExNvqWjFvaT5WxeOHqr1XaVfeW.KruIMy8zV7itVHYcnH/G", "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 999);
        }
    }
}
