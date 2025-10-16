using DLCompetencyAssessments.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetencyAssessment.Controllers
{
    public class CaseStudyMappingController : Controller
    {
        private readonly UserContext _context;

        public CaseStudyMappingController(UserContext context)
        {
            _context = context;
        }

        // GET: Mapping Page
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["Assessments"] = _context.AssessmentInfo
                .Select(a => new SelectListItem { Value = a.ID.ToString(), Text = a.Name })
                .ToList();

            return View(new CaseStudyMappingViewModel());
        }

        // POST: Load CaseStudies for Assessment
        [HttpPost]
        public IActionResult LoadCaseStudies(int assessmentId)
        {
            var caseStudies = _context.CaseStudyInfo
                .Where(cs => cs.AssessmentId == assessmentId)
                .Select(cs => new CaseStudySelection
                {
                    CaseStudyId = cs.Id,
                    CaseStudyText = cs.CaseStudyText,
                    IsSelected = false
                })
                .ToList();

            var vm = new CaseStudyMappingViewModel
            {
                AssessmentId = assessmentId,
                CaseStudies = caseStudies
            };

            ViewData["Assessments"] = _context.AssessmentInfo
                .Select(a => new SelectListItem { Value = a.ID.ToString(), Text = a.Name })
                .ToList();

            return View("Index", vm);
        }

        // POST: Save Mapping
        [HttpPost]
        public IActionResult SaveMapping(CaseStudyMappingViewModel model)
        {
            if (model.CaseStudies != null && model.CaseStudies.Any(cs => cs.IsSelected))
            {
                foreach (var cs in model.CaseStudies.Where(x => x.IsSelected))
                {
                    var mapping = new AssessmentCaseStudyMap
                    {
                        AssessmentId = model.AssessmentId,
                        CaseStudyId = cs.CaseStudyId
                    };
                    _context.AssessmentCaseStudyMapInfo.Add(mapping);
                }
                _context.SaveChanges();

                TempData["Message"] = "Mapping saved successfully!";
            }
            else
            {
                TempData["Error"] = "Please select at least one case study.";
            }

            return RedirectToAction("Index");
        }
    }
}
