using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_Hub.Migrations
{
    /// <inheritdoc />
    public partial class uniqueindexin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CoachTraineeSubscriptions_TraineeId",
                table: "CoachTraineeSubscriptions");

            migrationBuilder.CreateIndex(
                name: "IX_CoachTraineeSubscriptions_TraineeId",
                table: "CoachTraineeSubscriptions",
                column: "TraineeId",
                unique: true,
                filter: "[State]='pending'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CoachTraineeSubscriptions_TraineeId",
                table: "CoachTraineeSubscriptions");

            migrationBuilder.CreateIndex(
                name: "IX_CoachTraineeSubscriptions_TraineeId",
                table: "CoachTraineeSubscriptions",
                column: "TraineeId");
        }
    }
}
