using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartSocietyManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FullName", "PasswordHash", "RoleId" },
                values: new object[] { 1, "admin@smartsociety.com", "System Administrator", "AQAAAAIAAYagAAAAEHp53FywpgEQ6vRex5m4Qt6xq7ti6eh/WI+xT4SqGxEzsGyL1Hb81CVlOENwJG+8rA==", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);
        }
    }
}
