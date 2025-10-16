using DLCompetencyAssessments.DLAbstract;
using DLCompetencyAssessments.DLRepository;
using DLCompetencyAssessments.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CompetencyAssessment.Controllers

{
    public class UserDetailsController : Controller
    {
        private readonly IDLUserDetails _repo;

        // Constructor - still using your repository
        public UserDetailsController(UserContext context)
        {
            _repo = new DLUserDetails(new DbContextOptionsBuilder<UserContext>()
                .UseSqlServer(context.Database.GetDbConnection().ConnectionString)
                .Options);
        }

        // GET: /UserDetails/
        public IActionResult Index()
        {
            List<UserDetail> lst = _repo.GetAllUserDetails();
            return View(lst);
        }

    }
}
