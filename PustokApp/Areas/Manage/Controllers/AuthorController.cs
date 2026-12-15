using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Data;

namespace PustokApp.Areas.Manage.Controllers;

    [Area("Manage")]
public class AuthorController(PustokDbContext context) : Controller
{
    public IActionResult Index()
    {
        var authors = context.Authors.Include(a => a.Books).AsNoTracking().ToList();
        return View(authors);
    }
}
