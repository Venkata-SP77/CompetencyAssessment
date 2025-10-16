using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class AssessmentCaseStudyMap
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key to Assessment
        [Required]
        [ForeignKey("Assessment")]
        public int AssessmentId { get; set; }
        public AssessmentDetail? Assessment { get; set; }   // Navigation Property

        // Foreign Key to CaseStudy
        [Required]
        [ForeignKey("CaseStudy")]
        public int CaseStudyId { get; set; }
        public CaseStudy? CaseStudy { get; set; }   // Navigation Property
    }
}
