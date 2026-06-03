using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers
{
    public class CriteriaController : Controller
    {
        private readonly ExamPlannerRepository _repository;

        public CriteriaController(ExamPlannerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var criteria = await _repository.GetEvaluationCriteriaAsync();
            return View(criteria);
        }
    }
}