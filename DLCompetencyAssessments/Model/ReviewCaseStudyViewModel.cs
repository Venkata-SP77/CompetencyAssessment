using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class ReviewCaseStudyViewModel
    {
        public int ID { get; set; }
        public int AssessmentId { get; set; }
        public string CaseStudyText { get; set; } = string.Empty;

        public string Solution1 { get; set; } = string.Empty;
        public int Solution1CompetencyId { get; set; }

        public string? Solution2 { get; set; }
        public int? Solution2CompetencyId { get; set; }

        public string? Solution3 { get; set; }
        public int? Solution3CompetencyId { get; set; }

        public string? Solution4 { get; set; }
        public int? Solution4CompetencyId { get; set; }

        [Required(ErrorMessage = "Comment is mandatory")]

        public string? ReviewComment { get; set; }

        public bool IsReviewed { get; set; } = false;

    }
}
