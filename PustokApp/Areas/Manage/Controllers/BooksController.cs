using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Data;

namespace PustokApp.Areas.Manage.Controllers;

[Area("Manage")]
public class BooksController(PustokDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var books = await context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .OrderBy(b => b.Name)
            .ToListAsync();

        return View(books);
    }
}
