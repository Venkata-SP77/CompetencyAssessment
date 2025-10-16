using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLCompetencyAssessments.Migrations
{
    /// <inheritdoc />
    public partial class AddAssessmentCaseStudyMapAndFixCaseStudy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "CaseStudyInfo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AssessmentCaseStudyMapInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentId = table.Column<int>(type: "int", nullable: false),
                    CaseStudyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentCaseStudyMapInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssessmentCaseStudyMapInfo_AssessmentDetails_AssessmentId",
                        column: x => x.AssessmentId,
                        principalTable: "AssessmentDetails",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssessmentCaseStudyMapInfo_CaseStudyInfo_CaseStudyId",
                        column: x => x.CaseStudyId,
                        principalTable: "CaseStudyInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentCaseStudyMapInfo_AssessmentId",
                table: "AssessmentCaseStudyMapInfo",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentCaseStudyMapInfo_CaseStudyId",
                table: "AssessmentCaseStudyMapInfo",
                column: "CaseStudyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssessmentCaseStudyMapInfo");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CaseStudyInfo");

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
    }
}
