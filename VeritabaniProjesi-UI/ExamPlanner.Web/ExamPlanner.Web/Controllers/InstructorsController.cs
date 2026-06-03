using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers;

public class InstructorsController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public InstructorsController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repository.GetInstructorsAsync());
    }
}
