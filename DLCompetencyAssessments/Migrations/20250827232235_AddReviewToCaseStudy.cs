using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLCompetencyAssessments.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewToCaseStudy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReviewed",
                table: "CaseStudyInfo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReviewComment",
                table: "CaseStudyInfo",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReviewed",
                table: "CaseStudyInfo");

            migrationBuilder.DropColumn(
                name: "ReviewComment",
                table: "CaseStudyInfo");
        }
    }
}
