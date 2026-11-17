using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_Hub.Migrations
{
    /// <inheritdoc />
    public partial class coachtraineeRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "CoachTraineeSubscriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "State",
                table: "CoachTraineeSubscriptions");
        }
    }
}
