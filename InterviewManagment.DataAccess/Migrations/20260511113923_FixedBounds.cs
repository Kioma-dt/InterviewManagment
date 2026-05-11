using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InterviewManagment.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FixedBounds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_DifficultyLevel_RightBorder",
                table: "InterviewersTask");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DifficultyLevel_RightBorder",
                table: "InterviewersTask",
                sql: "`DifficultyLevel` <= 10");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_DifficultyLevel_RightBorder",
                table: "InterviewersTask");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DifficultyLevel_RightBorder",
                table: "InterviewersTask",
                sql: "`DifficultyLevel` <= 0");
        }
    }
}
