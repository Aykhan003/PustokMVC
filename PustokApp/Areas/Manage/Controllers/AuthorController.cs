using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Areas.Manage.Dtos.AuthorDtos;
using PustokApp.Data;
using PustokApp.Models;

namespace PustokApp.Areas.Manage.Controllers;

    [Area("Manage")]
    [Authorize(Roles = "Admin")]
public class AuthorController(PustokDbContext context) : Controller
{
    public IActionResult Index()
    {
        var authors = context.Authors.Include(a => a.Books).AsNoTracking().ToList();
        return View(authors);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuthorCreateDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var fullname = dto.FullName.Trim();

        if (context.Authors.Any(a => a.FullName.ToLower() == fullname.ToLower()))
        {
            ModelState.AddModelError(nameof(dto.FullName), "This author already exists");
            return View(dto);
        } 

        await context.Authors.AddAsync(new Author
        {
            FullName = fullname
        });
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(Guid id)
    {
        var author = await context.Authors
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null)
            return NotFound();

        AuthorUpdateDto dto = new()
        {
            Id = author.Id,
            FullName = author.FullName
        };

        return View(dto);
    }

    // POST: /Manage/Author/Update/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Guid id, AuthorUpdateDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(dto);

        var author = await context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (author is null)
            return NotFound();

        var fullname = dto.FullName.Trim();

        if (await context.Authors.AnyAsync(a => a.Id != id && a.FullName.ToLower() == fullname.ToLower()))
        {
            ModelState.AddModelError(nameof(dto.FullName), "This author already exists");
            return View(dto);
        }

        author.FullName = fullname;
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Manage/Author/Delete/{id}
    public async Task<IActionResult> Delete(Guid id)
    {
        var author = await context.Authors
            .AsNoTracking()
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null)
            return NotFound();

        return View(author);
    }

    // POST: /Manage/Author/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var author = await context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null)
            return NotFound();

        if (author.Books is { Count: > 0 })
        {
            ModelState.AddModelError(string.Empty, "Cannot delete an author who has associated books.");
            return View(author);
        }

        context.Authors.Remove(author);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Manage/Author/Detail/{id}
    public async Task<IActionResult> Detail(Guid id)
    {
        var author = await context.Authors
            .AsNoTracking()
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null)
            return NotFound();

        return PartialView("_DetailModalPartial", author);
    }

}

