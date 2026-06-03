using ExamPlanner.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers
{
    public class BackupController : Controller
    {
        private readonly ExamPlannerRepository _repository;

        public BackupController(ExamPlannerRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<IActionResult> Create()
        {
            try
            {
                var result = await _repository.BackupDatabaseAsync();

                TempData["Success"] = $"{result.Sonuc} Dosya: {result.BackupDosyasi}";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Veritabanı yedeği alınırken hata oluştu: " + ex.Message;
            }

            return RedirectToAction("Index", "Criteria");
        }
    }
}