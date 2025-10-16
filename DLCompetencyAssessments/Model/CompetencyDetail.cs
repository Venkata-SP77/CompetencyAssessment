using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    [Table("CompetencyDetails")]
    public class CompetencyDetail
    {
        public int ID { get; set; }
        public required string Name { get; set; }
    }
}
