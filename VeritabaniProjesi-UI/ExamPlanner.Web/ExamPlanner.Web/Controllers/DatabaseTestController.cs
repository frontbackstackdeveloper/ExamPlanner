using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers;

public class DatabaseTestController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public DatabaseTestController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            ViewBag.Status = await _repository.TestConnectionAsync();
            ViewBag.IsSuccess = true;
        }
        catch (Exception ex)
        {
            ViewBag.Status = ex.Message;
            ViewBag.IsSuccess = false;
        }

        return View();
    }
}
