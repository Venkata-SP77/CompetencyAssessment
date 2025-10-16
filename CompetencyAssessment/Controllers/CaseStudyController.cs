using CompetencyAssessment.Models;
using DLCompetencyAssessments.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetencyAssessment.Controllers
{
    public class CaseStudyController : Controller
    {
        private readonly UserContext _context;

        public CaseStudyController(UserContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            // Populate dropdown lists
            ViewData["Assessments"] = _context.AssessmentInfo
                .Select(a => new SelectListItem
                {
                    Value = a.ID.ToString(),
                    Text = a.Name
                }).ToList();

            ViewData["Competencies"] = _context.CompetencyInfo
                .Select(c => new SelectListItem
                {
                    Value = c.ID.ToString(),
                    Text = c.Name
                }).ToList();

            return View();
        }

        // POST: CaseStudy/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CaseStudyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var competencies = new List<int>
        {
            model.Solution1CompetencyId,
            model.Solution2CompetencyId,
            model.Solution3CompetencyId,
            model.Solution4CompetencyId
        };

                // Check for duplicates
                if (competencies.GroupBy(c => c).Any(g => g.Count() > 1))
                {
                    ModelState.AddModelError("","Each solution must have a unique competency. Please select different competencies.");

                    // repopulate dropdowns before returning view
                    ViewData["Assessments"] = _context.AssessmentInfo
                 .Select(a => new SelectListItem
                 {
                     Value = a.ID.ToString(),
                     Text = a.Name
                 }).ToList();

                    ViewData["Competencies"] = _context.CompetencyInfo
                        .Select(c => new SelectListItem
                        {
                            Value = c.ID.ToString(),
                            Text = c.Name
                        }).ToList();
                    return View(model);
                }

                var caseStudy = new CaseStudy
                {
                    AssessmentId = model.AssessmentId,
                    CaseStudyText = model.CaseStudyText,
                    Solution1 = model.Solution1,
                    Solution1CompetencyId = model.Solution1CompetencyId,
                    Solution2 = model.Solution2,
                    Solution2CompetencyId = model.Solution2CompetencyId,
                    Solution3 = model.Solution3,
                    Solution3CompetencyId = model.Solution3CompetencyId,
                    Solution4 = model.Solution4,
                    Solution4CompetencyId = model.Solution4CompetencyId
                };

                _context.CaseStudyInfo.Add(caseStudy);
                _context.SaveChanges();

                ViewBag.Message = "Case Study created successfully and saved to database!";

                // Clear model so form resets
                ModelState.Clear();

                // Repopulate dropdowns again (needed after clearing model)
                ViewData["Assessments"] = _context.AssessmentInfo
                    .Select(a => new SelectListItem { Value = a.ID.ToString(), Text = a.Name }).ToList();

                ViewData["Competencies"] = _context.CompetencyInfo
                    .Select(c => new SelectListItem { Value = c.ID.ToString(), Text = c.Name }).ToList();

                return View(new CaseStudyViewModel()); // return empty form with success message
            }

            // repopulate dropdowns on validation error
            ViewData["Assessments"] = _context.AssessmentInfo
                .Select(a => new SelectListItem { Value = a.ID.ToString(), Text = a.Name }).ToList();

            ViewData["Competencies"] = _context.CompetencyInfo
                .Select(c => new SelectListItem { Value = c.ID.ToString(), Text = c.Name }).ToList();

            return View(model);
        }
       
    }
}
