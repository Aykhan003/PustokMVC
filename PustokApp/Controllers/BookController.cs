using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Data;
using PustokApp.ViewModels;

namespace PustokApp.Controllers;

public class BookController(PustokDbContext context) : Controller
{
    public IActionResult Details(Guid id)
    {
        var book = context.Books
            .Include(x => x.Author)
            .Include(x => x.BookImages)
            .Include(x => x.BookTags)
            .ThenInclude(x => x.Tag)
            .FirstOrDefault(x => x.Id == id);

        if (book is null)
            return NotFound();

        BookVm bookVm = new()
        {
            Book = book,
            RelatedBooks = context.Books.Include(x => x.Author)
                .Include(x => x.BookImages)
                .Where(b => b.AuthorId == book.AuthorId && b.Id != book.Id).Take(4).ToList()
        };
        return View(bookVm);
    }

    public IActionResult BookModal(Guid id)
    {
        var book = context.Books
            .Include(x => x.Author)
            .Include(x => x.BookImages)
            .Include(x => x.BookTags)
            .ThenInclude(x => x.Tag)
            .FirstOrDefault(x => x.Id == id);
        if (book is null)
            return NotFound();
        return PartialView("_BookModalPartial", book);
    }
}
