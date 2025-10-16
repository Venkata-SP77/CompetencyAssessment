using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLCompetencyAssessments.Migrations
{
    /// <inheritdoc />
    public partial class AddCaseStudyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaseStudyInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentId = table.Column<int>(type: "int", nullable: false),
                    CaseStudyText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Solution1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Solution1CompetencyId = table.Column<int>(type: "int", nullable: false),
                    Solution2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Solution2CompetencyId = table.Column<int>(type: "int", nullable: true),
                    Solution3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Solution3CompetencyId = table.Column<int>(type: "int", nullable: true),
                    Solution4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Solution4CompetencyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseStudyInfo", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaseStudyInfo");
        }
    }
}
