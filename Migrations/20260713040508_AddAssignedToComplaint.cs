using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartSocietyManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedToComplaint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedTo",
                table: "Complaints",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "Complaints");
        }
    }
}
