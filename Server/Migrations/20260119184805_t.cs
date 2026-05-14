using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class t : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "Phone", "Role", "UserName" },
                values: new object[] { 1, "manager@gmail.com", "$2a$11$jFQwf2yFH1k70jNpm9.eVe2FfgzNeTNk6cLcWHRXVBLWUZAVUZImO", "", "manager", "manager" });
        }
    }
}
