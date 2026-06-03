using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers;

public class DashboardController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public DashboardController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _repository.GetDashboardAsync();
        return View(model);
    }
}
