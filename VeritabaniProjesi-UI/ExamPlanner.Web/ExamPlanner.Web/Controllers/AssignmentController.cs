using ExamPlanner.Web.Models;
using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ExamPlanner.Web.Controllers;

public class AssignmentController : Controller
{
    private readonly ExamPlannerRepository _repository;

    public AssignmentController(ExamPlannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index(int? examId)
    {
        var model = new AssignmentPageViewModel
        {
            Exams = await _repository.GetExamOptionsAsync(),
            SelectedExamId = examId
        };

        ViewBag.SelectedExamIsAssigned = false;
        ViewBag.SelectedExamStatus = null;

        if (examId.HasValue)
        {
            var selectedExam = model.Exams.FirstOrDefault(x => x.ExamId == examId.Value);
            var selectedStatus = selectedExam?.Status?.Trim();

            ViewBag.SelectedExamStatus = selectedStatus;

            var isAssigned = string.Equals(
                selectedStatus,
                "Atandı",
                StringComparison.OrdinalIgnoreCase
            );

            ViewBag.SelectedExamIsAssigned = isAssigned;

            if (!isAssigned)
            {
                try
                {
                    model.Recommendations = await _repository.GetRecommendedClassroomsAsync(examId.Value);
                }
                catch (SqlException ex)
                {
                    TempData["Error"] = ex.Message;
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                }
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(int examId)
    {
        try
        {
            var exams = await _repository.GetExamOptionsAsync();
            var selectedExam = exams.FirstOrDefault(x => x.ExamId == examId);

            if (selectedExam == null)
            {
                TempData["Error"] = "Seçilen sınav bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (string.Equals(selectedExam.Status?.Trim(), "Atandı", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Bu sınava daha önce derslik/gözetmen ataması yapılmış.";
                return RedirectToAction(nameof(Index), new { examId });
            }

            var result = await _repository.CreateAssignmentAsync(examId, "Admin");
            TempData["Success"] = $"{result.Message} Atanan salon sayısı: {result.AssignedRoomCount}.";
        }
        catch (SqlException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index), new { examId });
    }
}