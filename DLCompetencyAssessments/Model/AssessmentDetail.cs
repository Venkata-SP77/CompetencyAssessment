using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    [Table("AssessmentDetails")]
    public class AssessmentDetail
    {
        public int ID { get; set; }
        public required string Name { get; set; }
        public DateTime AssessmentDate { get; set; }
    }
}
