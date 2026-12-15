using Microsoft.AspNetCore.Mvc;

namespace PustokApp.Areas.Manage.Controllers
{
    public class AdminController : Controller
    {
        [Area("Manage")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
