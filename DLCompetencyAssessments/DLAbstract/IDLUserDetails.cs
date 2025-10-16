using DLCompetencyAssessments.DLRepository;
using DLCompetencyAssessments.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLCompetencyAssessments.DLAbstract
{
    public interface IDLUserDetails 
    {
        List<UserDetail> GetAllUserDetails();
        UserDetail? GetUserDetailById(int id);
    }
}
