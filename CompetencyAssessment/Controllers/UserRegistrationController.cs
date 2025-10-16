using CompetencyAssessment.Models;
using DLCompetencyAssessments.Model;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
namespace CompetencyAssessment.Controllers
{
    public class UserRegistrationController : Controller
    {
        private readonly UserContext _context;

        public UserRegistrationController(UserContext context)
        {
            _context = context;
        }

        // GET: Registration page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Save new user
        [HttpPost]
        public IActionResult Register(RegisterViewModel user)
        {
            if (ModelState.IsValid)
            {
                Random obj = new Random();
                int otp = obj.Next(100000, 999999);

                var newUser = new UserDetail
                {
                    UserID = user.UserID,
                    Name = user.Name,
                    EmpID = user.EmpID,
                    Email = user.Email,
                    DesignationID = user.DesignationID,
                    Password = otp.ToString(),
                    IsActive = user.IsActive,
                    CreatedBy = user.UserID,
                    ModifiedBy = user.UserID,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    PasswordChangeDate = DateTime.UtcNow
                };
                try
                {
                    _context.UserInfo.Add(newUser);
                    _context.SaveChanges();

                    //Send email
                    ULCompetencyAssessment.Utility_CompetencyAssessment utility = new ULCompetencyAssessment.Utility_CompetencyAssessment();
                    string subject = "Your Competency Assessment Password";
                    string body = $"Hello {newUser.Name},<br/><br/>Your account has been created. Your password is: <b>{newUser.Password}</b>";
                    string emailResult = utility.SendEmail("pallavenkat002@gmail.com", newUser.Email, subject, body);

                    if (emailResult != "Success")
                    {
                        TempData["Error"] = "User saved but failed to send email: " + emailResult;
                    }
                    else
                    {
                        TempData["Message"] = $"User registered successfully! Password sent to {newUser.Email}";
                    }


                    return RedirectToAction("Details", user);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error saving user: " + ex.Message);
                }

                
            }

            return View(user);
        }

        // Add this action to show user details


        public IActionResult List()
        {
            var users = _context.UserInfo.ToList();
            return View(users);
        }
        public IActionResult Details(RegisterViewModel user)
        {
            if (user == null)
                return RedirectToAction("Register"); // fallback

            return View(user);
        }
    }
}
