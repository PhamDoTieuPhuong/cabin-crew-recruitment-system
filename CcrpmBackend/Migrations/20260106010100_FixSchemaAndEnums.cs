using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CcrpmBackend.Migrations
{
    /// <inheritdoc />
    public partial class FixSchemaAndEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalScore",
                table: "TestAttempts",
                newName: "Score");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "TestQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AdminReviewNote",
                table: "TestAttempts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminReviewerId",
                table: "TestAttempts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExaminerFeedback",
                table: "TestAttempts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExaminerId",
                table: "TestAttempts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ExaminerScore",
                table: "TestAttempts",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GradingStatus",
                table: "TestAttempts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "TestQuestions");

            migrationBuilder.DropColumn(
                name: "AdminReviewNote",
                table: "TestAttempts");

            migrationBuilder.DropColumn(
                name: "AdminReviewerId",
                table: "TestAttempts");

            migrationBuilder.DropColumn(
                name: "ExaminerFeedback",
                table: "TestAttempts");

            migrationBuilder.DropColumn(
                name: "ExaminerId",
                table: "TestAttempts");

            migrationBuilder.DropColumn(
                name: "ExaminerScore",
                table: "TestAttempts");

            migrationBuilder.DropColumn(
                name: "GradingStatus",
                table: "TestAttempts");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "TestAttempts",
                newName: "TotalScore");
        }
    }
}
