using CompetencyAssessment.Models;
using DLCompetencyAssessments.Model;
using Microsoft.AspNetCore.Mvc;

namespace CompetencyAssessment.Controllers
{
    public class ChangePasswordController : Controller
    {
        private readonly UserContext _context;

        public ChangePasswordController(UserContext context)
        {
            _context = context;
        }

        // GET: Change Password Page
        [HttpGet]
        public IActionResult Change()
        {
            return View();
        }

        // POST: Change Password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Change(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var user = _context.UserInfo.FirstOrDefault(u => u.UserID == model.UserID);

                if (user == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    return View(model);
                }

                if (user.Password != model.OldPassword)
                {
                    ModelState.AddModelError("", "Old password does not match.");
                    return View(model);
                }

                user.Password = model.NewPassword;
                user.PasswordChangeDate = DateTime.UtcNow;
                user.ModifiedDate = DateTime.UtcNow;
                user.ModifiedBy = model.UserID;

                _context.SaveChanges();

                TempData["Message"] = "Password changed successfully!";
                return RedirectToAction("Change", "ChangePassword");
            }

            return View(model);
        }
    }
}
