using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_Hub.Migrations
{
    /// <inheritdoc />
    public partial class updatecoachapplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "CoachApplications",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bio",
                table: "CoachApplications");
        }
    }
}
