using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_Hub.Migrations
{
    /// <inheritdoc />
    public partial class TrainingPlaneEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrainingPlane_CoachTraineeAssignmentId",
                table: "TrainingPlane");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlane_CoachTraineeSubscriptionId",
                table: "TrainingPlane");

            migrationBuilder.DropColumn(
                name: "CoachTraineeAssignmentId",
                table: "TrainingPlane");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlane_CoachTraineeSubscriptionId",
                table: "TrainingPlane",
                column: "CoachTraineeSubscriptionId",
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrainingPlane_CoachTraineeSubscriptionId",
                table: "TrainingPlane");

            migrationBuilder.AddColumn<int>(
                name: "CoachTraineeAssignmentId",
                table: "TrainingPlane",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlane_CoachTraineeAssignmentId",
                table: "TrainingPlane",
                column: "CoachTraineeAssignmentId",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlane_CoachTraineeSubscriptionId",
                table: "TrainingPlane",
                column: "CoachTraineeSubscriptionId");
        }
    }
}
