using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class CaseStudyMappingViewModel
    {
        public int AssessmentId { get; set; }
        public List<CaseStudySelection> CaseStudies { get; set; } = new();
    }

    public class CaseStudySelection
    {
        public int CaseStudyId { get; set; }
        public string CaseStudyText { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}
