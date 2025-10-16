using CompetencyAssessment.Models;
using DLCompetencyAssessments.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetencyAssessment.Controllers
{
    public class ReviewCaseStudyController : Controller
    {
        private readonly UserContext _context;

        public ReviewCaseStudyController(UserContext context)
        {
            _context = context;
        }

       
        // Show all case studies except his own & already reviewed
        [HttpGet]
        public IActionResult ReviewList()
        {
            var loggedInUser = HttpContext.Session.GetString("UserID"); // or however you track login
            if (string.IsNullOrEmpty(loggedInUser))
            {
                // Not logged in -> redirect to login
                return RedirectToAction("Login", "Account");
            }
            var caseStudies = _context.CaseStudyInfo
                .Where(cs => !cs.IsReviewed && cs.CreatedBy != loggedInUser)
                .ToList();

            return View(caseStudies);
        }

        // GET: Review
        [HttpGet]
        public IActionResult ReviewEdit(int id)
        {
            var loggedInUser = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(loggedInUser))
            {
                return RedirectToAction("Login", "Account");
            }
            var caseStudy = _context.CaseStudyInfo.FirstOrDefault(c => c.Id == id);
            if (caseStudy == null)
            {
                return NotFound();
            }

            var model = new ReviewCaseStudyViewModel
            {
                ID = caseStudy.Id,
                AssessmentId = caseStudy.AssessmentId,
                CaseStudyText = caseStudy.CaseStudyText,
                Solution1 = caseStudy.Solution1,
                Solution1CompetencyId = caseStudy.Solution1CompetencyId,
                Solution2 = caseStudy.Solution2,
                Solution2CompetencyId = caseStudy.Solution2CompetencyId,
                Solution3 = caseStudy.Solution3,
                Solution3CompetencyId = caseStudy.Solution3CompetencyId,
                Solution4 = caseStudy.Solution4,
                Solution4CompetencyId = caseStudy.Solution4CompetencyId,
                ReviewComment = caseStudy.ReviewComment,
                IsReviewed = caseStudy.IsReviewed
            };

            ViewData["Assessments"] = _context.AssessmentInfo
                .Select(a => new SelectListItem { Value = a.ID.ToString(), Text = a.Name }).ToList();

            ViewData["Competencies"] = _context.CompetencyInfo
                .Select(c => new SelectListItem { Value = c.ID.ToString(), Text = c.Name }).ToList();

            return View(model);
        }


        // POST: Save review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReviewEdit(ReviewCaseStudyViewModel model)
        {
            var loggedInUser = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(loggedInUser))
            {
                return RedirectToAction("Login", "Account");
            }
            if (string.IsNullOrWhiteSpace(model.ReviewComment))
            {
                ModelState.AddModelError("ReviewComment", "Review comment is required.");
            }

            if (ModelState.IsValid)
            {
                var caseStudy = _context.CaseStudyInfo.Find(model.ID);
                if (caseStudy != null)
                {
                    // ✅ allow reviewer to edit text + solutions
                    caseStudy.CaseStudyText = model.CaseStudyText;
                    

                    // ✅ review fields
                    caseStudy.ReviewComment = model.ReviewComment;
                    caseStudy.IsReviewed = model.IsReviewed;

                    _context.SaveChanges();
                    var preview = string.IsNullOrEmpty(caseStudy.CaseStudyText)
                ? "(no title)"
                : caseStudy.CaseStudyText.Substring(0, Math.Min(50, caseStudy.CaseStudyText.Length));


                    // ✅ Send email notification to creator
                    if (!string.IsNullOrEmpty(caseStudy.CreatedBy))
                    {
                        var creator = _context.UserInfo
                                              .FirstOrDefault(u => u.UserID == caseStudy.CreatedBy);

                        if (creator != null && !string.IsNullOrEmpty(creator.Email))
                        {
                            ULCompetencyAssessment.Utility_CompetencyAssessment utility =
                                new ULCompetencyAssessment.Utility_CompetencyAssessment();

                            string subject = "Your Case Study Has Been Reviewed";
                            string body = $@"
                        Hello {creator.Name},<br/><br/>
                        Your Case Study titled <b>{preview}</b> 
                        has been reviewed.<br/><br/>
                        <b>Reviewer Comments:</b><br/>
                        {caseStudy.ReviewComment}<br/><br/>
                        Regards,<br/>
                        Competency Assessment Team";

                            string emailResult = utility.SendEmail(
                                "pallavenkat002@gmail.com",  // from address
                                creator.Email,               // to address
                                subject,
                                body
                            );

                            if (emailResult != "Success")
                            {
                                TempData["Error"] = "Review saved but failed to send email: " + emailResult;
                            }
                            else
                            {
                                TempData["Message"] = $"Review saved successfully! Email sent to {creator.Email}";
                            }
                        }
                    }

                    return RedirectToAction("ReviewList");
                }
            }

            return View(model);
        }
    }
}
