using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers;

public class CoursesController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public CoursesController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repository.GetCoursesAsync());
    }
}
