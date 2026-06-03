using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers;

public class ClassroomsController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public ClassroomsController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repository.GetClassroomsAsync());
    }
}
