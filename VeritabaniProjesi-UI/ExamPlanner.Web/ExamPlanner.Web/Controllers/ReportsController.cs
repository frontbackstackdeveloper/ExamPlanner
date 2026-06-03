using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers;

public class ReportsController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public ReportsController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repository.GetReportsAsync());
    }
}
