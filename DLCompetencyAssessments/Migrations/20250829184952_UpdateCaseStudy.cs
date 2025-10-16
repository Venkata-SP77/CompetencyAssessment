using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLCompetencyAssessments.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCaseStudy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "CaseStudyInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudyInfo_CreatedByUserId",
                table: "CaseStudyInfo",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStudyInfo_UserDetails_CreatedByUserId",
                table: "CaseStudyInfo",
                column: "CreatedByUserId",
                principalTable: "UserDetails",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseStudyInfo_UserDetails_CreatedByUserId",
                table: "CaseStudyInfo");

            migrationBuilder.DropIndex(
                name: "IX_CaseStudyInfo_CreatedByUserId",
                table: "CaseStudyInfo");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CaseStudyInfo");
        }
    }
}
