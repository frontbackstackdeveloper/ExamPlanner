using Microsoft.AspNetCore.Mvc;

namespace ExamPlanner.Web.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginAsAdmin()
        {
            HttpContext.Session.SetString("UserRole", "Yönetici");
            HttpContext.Session.SetString("DbUser", "App_Admin");

            TempData["Success"] = "Yönetici girişi yapıldı. Veritabanı rol senaryosu: App_Admin";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult LoginAsViewer()
        {
            HttpContext.Session.SetString("UserRole", "Gözetmen");
            HttpContext.Session.SetString("DbUser", "App_Viewer");

            TempData["Success"] = "Gözetmen girişi yapıldı. Veritabanı rol senaryosu: App_Viewer";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            TempData["Success"] = "Çıkış yapıldı.";
            return RedirectToAction("Index", "Login");
        }
    }
}