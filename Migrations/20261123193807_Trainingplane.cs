using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_Hub.Migrations
{
    /// <inheritdoc />
    public partial class Trainingplane : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exsercises_TrainingPlane_TrainingPlaneID",
                table: "Exsercises");

            migrationBuilder.RenameColumn(
                name: "TrainingPlaneID",
                table: "Exsercises",
                newName: "TrainingPlaneDayId");

            migrationBuilder.RenameColumn(
                name: "RepsinGroup",
                table: "Exsercises",
                newName: "Sets");

            migrationBuilder.RenameColumn(
                name: "Group",
                table: "Exsercises",
                newName: "RestSeconds");

            migrationBuilder.RenameIndex(
                name: "IX_Exsercises_TrainingPlaneID",
                table: "Exsercises",
                newName: "IX_Exsercises_TrainingPlaneDayId");

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishAt",
                table: "TrainingPlane",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Exsercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Exsercises",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Repetitions",
                table: "Exsercises",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TrainingPlaneDay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingPlaneId = table.Column<int>(type: "int", nullable: false),
                    DayNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingPlaneDay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingPlaneDay_TrainingPlane_TrainingPlaneId",
                        column: x => x.TrainingPlaneId,
                        principalTable: "TrainingPlane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlane_CoachTraineeAssignmentId",
                table: "TrainingPlane",
                column: "CoachTraineeAssignmentId",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlaneDay_TrainingPlaneId",
                table: "TrainingPlaneDay",
                column: "TrainingPlaneId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exsercises_TrainingPlaneDay_TrainingPlaneDayId",
                table: "Exsercises",
                column: "TrainingPlaneDayId",
                principalTable: "TrainingPlaneDay",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exsercises_TrainingPlaneDay_TrainingPlaneDayId",
                table: "Exsercises");

            migrationBuilder.DropTable(
                name: "TrainingPlaneDay");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlane_CoachTraineeAssignmentId",
                table: "TrainingPlane");

            migrationBuilder.DropColumn(
                name: "FinishAt",
                table: "TrainingPlane");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Exsercises");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Exsercises");

            migrationBuilder.DropColumn(
                name: "Repetitions",
                table: "Exsercises");

            migrationBuilder.RenameColumn(
                name: "TrainingPlaneDayId",
                table: "Exsercises",
                newName: "TrainingPlaneID");

            migrationBuilder.RenameColumn(
                name: "Sets",
                table: "Exsercises",
                newName: "RepsinGroup");

            migrationBuilder.RenameColumn(
                name: "RestSeconds",
                table: "Exsercises",
                newName: "Group");

            migrationBuilder.RenameIndex(
                name: "IX_Exsercises_TrainingPlaneDayId",
                table: "Exsercises",
                newName: "IX_Exsercises_TrainingPlaneID");

            migrationBuilder.AddForeignKey(
                name: "FK_Exsercises_TrainingPlane_TrainingPlaneID",
                table: "Exsercises",
                column: "TrainingPlaneID",
                principalTable: "TrainingPlane",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
