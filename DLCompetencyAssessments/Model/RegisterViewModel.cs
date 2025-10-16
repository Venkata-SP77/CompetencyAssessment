using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class RegisterViewModel
    {
        [Required]
        public string UserID { get; set; } = string.Empty;
        
        [Required]
        public string Name { get; set; } = string.Empty; // Fix: Initialize to string.Empty
        [Required]
        public string EmpID { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public int DesignationID { get; set; }
        [Required]
        public bool IsActive { get; set; }

    }
}
