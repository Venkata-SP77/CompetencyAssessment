using DLCompetencyAssessments.DLAbstract;
using DLCompetencyAssessments.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.DLRepository
{
    public class DLUserDetails : IDLUserDetails
    {
        private readonly UserContext _context;

        // constructor takes DbContextOptions
        public DLUserDetails(DbContextOptions<UserContext> options)
        {
            _context = new UserContext(options);
        }

        public List<UserDetail> GetAllUserDetails()
        {
            return _context.UserInfo.ToList();
        }

        public UserDetail? GetUserDetailById(int id)
        {
            return _context.UserInfo.FirstOrDefault(u => u.ID == id);
        }

    }
}
