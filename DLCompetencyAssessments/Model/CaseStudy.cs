using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class CaseStudy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AssessmentId { get; set; }   // Foreign Key

        [Required]
        public string CaseStudyText { get; set; } = string.Empty;

        // Solutions with Competency mapping
        public string Solution1 { get; set; } = string.Empty;
        public int Solution1CompetencyId { get; set; }

        public string? Solution2 { get; set; }
        public int? Solution2CompetencyId { get; set; }

        public string? Solution3 { get; set; }
        public int? Solution3CompetencyId { get; set; }

        public string? Solution4 { get; set; }
        public int? Solution4CompetencyId { get; set; }

        [Column("CreatedBy")]
        public string CreatedBy { get; set; } = string.Empty;
        // 🔹 Review fields
        public bool IsReviewed { get; set; } = false;
        public string? ReviewComment { get; set; }
    }
}
