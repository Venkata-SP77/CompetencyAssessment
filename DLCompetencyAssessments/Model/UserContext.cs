using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.Model
{
    public class UserContext : DbContext
    {
        public UserContext(DbContextOptions<UserContext> options) : base(options)
        {
        }
        public UserContext()
        {
        }

        public DbSet<UserDetail> UserInfo { get; set; }
        public DbSet<CompetencyDetail> CompetencyInfo { get; set; }
        public DbSet<AssessmentDetail> AssessmentInfo { get; set; }
        public DbSet<CaseStudy> CaseStudyInfo { get; set; }
        public DbSet<AssessmentCaseStudyMap> AssessmentCaseStudyMapInfo{ get; set; }





        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=SIDDU;Database=UserDetails_DB;Integrated Security=true;TrustServerCertificate=True;");
            }
        }
    }

 }
