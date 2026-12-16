using Microsoft.AspNetCore.Mvc;

namespace PustokApp.Areas.Manage.Controllers;

[Area("Manage")]
public class BooksController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
