using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PustokApp.Areas.Manage.Dtos;
using PustokApp.Data;
using PustokApp.Models;

namespace PustokApp.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(Roles = "Admin")]
public class BooksController(PustokDbContext context, IWebHostEnvironment environment) : Controller
{
    private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSize = 3 * 1024 * 1024; // 3 MB

    public async Task<IActionResult> Index()
    {
        var books = await context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .OrderBy(b => b.Name)
            .ToListAsync();

        return View(books);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new BookCreateDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookCreateDto dto)
    {
        if (await context.Books.AnyAsync(b => b.Code == dto.Code))
            ModelState.AddModelError(nameof(dto.Code), "This book code is already in use.");

        ValidateImageFile(dto.MainImageFile, nameof(dto.MainImageFile), isRequired: true);
        ValidateImageFile(dto.HoverImageFile, nameof(dto.HoverImageFile), isRequired: true);

        if (dto.AdditionalImageFiles is { Count: > 0 })
        {
            foreach (var file in dto.AdditionalImageFiles)
                ValidateImageFile(file, nameof(dto.AdditionalImageFiles), isRequired: false);
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(dto.AuthorId);
            return View(dto);
        }

        var mainImageUrl = await SaveBookImageAsync(dto.MainImageFile!);
        var hoverImageUrl = await SaveBookImageAsync(dto.HoverImageFile!);

        var book = new Book
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Code = dto.Code.Trim(),
            Price = dto.Price,
            DiscountPercent = dto.DiscountPercent,
            InStock = dto.InStock,
            IsFeatured = dto.IsFeatured,
            IsNew = dto.IsNew,
            AuthorId = dto.AuthorId,
            MainImageUrl = mainImageUrl,
            HoverImageUrl = hoverImageUrl,
            BookTags = dto.TagIds.Distinct().Select(tagId => new BookTag { TagId = tagId }).ToList(),
            BookImages = []
        };

        if (dto.AdditionalImageFiles is { Count: > 0 })
        {
            foreach (var file in dto.AdditionalImageFiles)
            {
                var imageUrl = await SaveBookImageAsync(file);
                book.BookImages.Add(new BookImage { ImageUrl = imageUrl });
            }
        }

        context.Books.Add(book);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(Guid id)
    {
        var book = await context.Books
            .Include(b => b.BookTags)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return NotFound();

        var dto = new BookUpdateDto
        {
            Id = book.Id,
            Name = book.Name,
            Description = book.Description,
            Code = book.Code,
            Price = book.Price,
            DiscountPercent = book.DiscountPercent,
            InStock = book.InStock,
            IsFeatured = book.IsFeatured,
            IsNew = book.IsNew,
            AuthorId = book.AuthorId,
            TagIds = book.BookTags.Select(bt => bt.TagId).ToList(),
            ExistingMainImageUrl = book.MainImageUrl,
            ExistingHoverImageUrl = book.HoverImageUrl
        };

        await PopulateDropdownsAsync(book.AuthorId);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(BookUpdateDto dto)
    {
        var book = await context.Books
            .Include(b => b.BookTags)
            .Include(b => b.BookImages)
            .FirstOrDefaultAsync(b => b.Id == dto.Id);

        if (book is null)
            return NotFound();

        if (await context.Books.AnyAsync(b => b.Code == dto.Code && b.Id != dto.Id))
            ModelState.AddModelError(nameof(dto.Code), "This book code is already in use.");

        ValidateImageFile(dto.MainImageFile, nameof(dto.MainImageFile), isRequired: false);
        ValidateImageFile(dto.HoverImageFile, nameof(dto.HoverImageFile), isRequired: false);

        if (dto.AdditionalImageFiles is { Count: > 0 })
        {
            foreach (var file in dto.AdditionalImageFiles)
                ValidateImageFile(file, nameof(dto.AdditionalImageFiles), isRequired: false);
        }

        if (!ModelState.IsValid)
        {
            dto.ExistingMainImageUrl = book.MainImageUrl;
            dto.ExistingHoverImageUrl = book.HoverImageUrl;
            await PopulateDropdownsAsync(dto.AuthorId);
            return View(dto);
        }

        book.Name = dto.Name.Trim();
        book.Description = dto.Description.Trim();
        book.Code = dto.Code.Trim();
        book.Price = dto.Price;
        book.DiscountPercent = dto.DiscountPercent;
        book.InStock = dto.InStock;
        book.IsFeatured = dto.IsFeatured;
        book.IsNew = dto.IsNew;
        book.AuthorId = dto.AuthorId;

        if (dto.MainImageFile is not null)
        {
            DeleteBookImageIfUploaded(book.MainImageUrl);
            book.MainImageUrl = await SaveBookImageAsync(dto.MainImageFile);
        }

        if (dto.HoverImageFile is not null)
        {
            DeleteBookImageIfUploaded(book.HoverImageUrl);
            book.HoverImageUrl = await SaveBookImageAsync(dto.HoverImageFile);
        }

        if (dto.AdditionalImageFiles is { Count: > 0 })
        {
            foreach (var file in dto.AdditionalImageFiles)
            {
                var imageUrl = await SaveBookImageAsync(file);
                book.BookImages.Add(new BookImage { BookId = book.Id, ImageUrl = imageUrl });
            }
        }

        var selectedTagIds = dto.TagIds.Distinct().ToHashSet();
        var toRemove = book.BookTags.Where(bt => !selectedTagIds.Contains(bt.TagId)).ToList();
        context.BookTags.RemoveRange(toRemove);

        var existingTagIds = book.BookTags.Select(bt => bt.TagId).ToHashSet();
        foreach (var tagId in selectedTagIds.Where(id => !existingTagIds.Contains(id)))
        {
            book.BookTags.Add(new BookTag { BookId = book.Id, TagId = tagId });
        }

        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var book = await context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .Include(b => b.BookTags)
            .ThenInclude(bt => bt.Tag)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return NotFound();

        return PartialView("_BookDetailModalPartial", book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var book = await context.Books
            .Include(b => b.BookImages)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return NotFound();

        DeleteBookImageIfUploaded(book.MainImageUrl);
        DeleteBookImageIfUploaded(book.HoverImageUrl);
        foreach (var img in book.BookImages)
            DeleteBookImageIfUploaded(img.ImageUrl);

        context.Books.Remove(book);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Book deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(Guid? selectedAuthorId = null)
    {
        var authors = await context.Authors
            .AsNoTracking()
            .OrderBy(a => a.FullName)
            .ToListAsync();

        ViewBag.Authors = new SelectList(authors, nameof(Author.Id), nameof(Author.FullName), selectedAuthorId);
        ViewBag.Tags = await context.Tags
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    private void ValidateImageFile(IFormFile? file, string fieldName, bool isRequired)
    {
        if (file is null || file.Length == 0)
        {
            if (isRequired)
                ModelState.AddModelError(fieldName, "Image file is required.");
            return;
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(ext))
            ModelState.AddModelError(fieldName, "Only .jpg, .jpeg, .png, and .webp files are allowed.");

        if (file.Length > MaxFileSize)
            ModelState.AddModelError(fieldName, "Image file size cannot exceed 3 MB.");
    }

    private async Task<string> SaveBookImageAsync(IFormFile file)
    {
        var uploadDir = Path.Combine(environment.WebRootPath, "uploads", "books");
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var filePath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/books/{fileName}";
    }

    private void DeleteBookImageIfUploaded(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/uploads/books/", StringComparison.OrdinalIgnoreCase))
            return;

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(environment.WebRootPath, relativePath);
        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
    }
}
