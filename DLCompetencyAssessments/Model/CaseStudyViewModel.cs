using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class CaseStudyViewModel
    {
        [Required]
        public int AssessmentId { get; set; }   // For Assessment dropdown

        [Required]
        public string CaseStudyText { get; set; } = string.Empty;  // Case Study text area

        // Solution 1
        [Required]
        public string Solution1 { get; set; } = string.Empty;
        [Required]
        public int Solution1CompetencyId { get; set; }

        // Solution 2
        public string Solution2 { get; set; } = string.Empty;
        public int Solution2CompetencyId { get; set; }

        // Solution 3
        public string Solution3 { get; set; } = string.Empty;
        public int Solution3CompetencyId { get; set; }

        // Solution 4
        public string Solution4 { get; set; } = string.Empty;
        public int Solution4CompetencyId { get; set; }

    }
}
