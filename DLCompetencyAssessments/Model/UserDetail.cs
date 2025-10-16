using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    [Table("UserDetails")]
    public class UserDetail
    {
        [Key]
        public int ID { get; set; }
        public required string UserID { get; set; }
        public required string Password { get; set; }
        public required string Name { get; set; }
        public string? EmpID { get; set; } // <-- Changed to nullable
        public string? Email { get; set; }
        public int DesignationID { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public required string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime PasswordChangeDate { get; set; }
    }
}
