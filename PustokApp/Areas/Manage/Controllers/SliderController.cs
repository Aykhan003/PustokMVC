using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Areas.Manage.Dtos;
using PustokApp.Data;
using PustokApp.Models;

namespace PustokApp.Areas.Manage.Controllers
{
    [Area("Manage")]
    [Authorize(Roles = "Admin")]
    public class SliderController(PustokDbContext context, IWebHostEnvironment environment) : Controller
    {
        private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        private const long MaxFileSize = 3 * 1024 * 1024; // 3 MB

        public async Task<IActionResult> Index()
        {
            var sliders = await context.Sliders
                .AsNoTracking()
                .OrderBy(s => s.Order)
                .ToListAsync();

            return View(sliders);
        }

        public IActionResult Create()
        {
            return View(new SliderCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SliderCreateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            if (!ValidateImage(dto.ImageFile, out string? error))
            {
                ModelState.AddModelError(nameof(dto.ImageFile), error!);
                return View(dto);
            }

            string fileName = await SaveImageAsync(dto.ImageFile);

            Slider slider = new()
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                ButtonUrl = dto.ButtonUrl.Trim(),
                ButtonText = dto.ButtonText.Trim(),
                Order = dto.Order,
                ImageUrl = fileName
            };

            await context.Sliders.AddAsync(slider);
            await context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Slider created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var slider = await context.Sliders
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (slider is null)
                return NotFound();

            SliderUpdateDto dto = new()
            {
                Id = slider.Id,
                Title = slider.Title,
                Description = slider.Description,
                ButtonUrl = slider.ButtonUrl,
                ButtonText = slider.ButtonText,
                Order = slider.Order,
                ExistingImageUrl = slider.ImageUrl
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, SliderUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var slider = await context.Sliders.FirstOrDefaultAsync(s => s.Id == id);
            if (slider is null)
                return NotFound();

            dto.ExistingImageUrl = slider.ImageUrl;

            if (!ModelState.IsValid)
                return View(dto);

            if (dto.ImageFile is not null)
            {
                if (!ValidateImage(dto.ImageFile, out string? error))
                {
                    ModelState.AddModelError(nameof(dto.ImageFile), error!);
                    return View(dto);
                }

                DeleteImageFile(slider.ImageUrl);
                slider.ImageUrl = await SaveImageAsync(dto.ImageFile);
            }

            slider.Title = dto.Title.Trim();
            slider.Description = dto.Description.Trim();
            slider.ButtonUrl = dto.ButtonUrl.Trim();
            slider.ButtonText = dto.ButtonText.Trim();
            slider.Order = dto.Order;

            await context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Slider updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var slider = await context.Sliders.FirstOrDefaultAsync(s => s.Id == id);
            if (slider is null)
                return NotFound();

            DeleteImageFile(slider.ImageUrl);
            context.Sliders.Remove(slider);
            await context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Slider deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private bool ValidateImage(IFormFile file, out string? error)
        {
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(ext))
            {
                error = "Only .jpg, .jpeg, .png, and .webp files are allowed.";
                return false;
            }

            if (file.Length > MaxFileSize)
            {
                error = "Image size cannot exceed 3 MB.";
                return false;
            }

            error = null;
            return true;
        }

        // GET: /Manage/Slider/Detail/{id}
        public async Task<IActionResult> Detail(Guid id)
        {
            var slider = await context.Sliders
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (slider is null)
                return NotFound();

            return PartialView("_SliderDetailModalPartial", slider);
        }


        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string webRoot = environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string folderPath = Path.Combine(webRoot, "uploads", "sliders");
            Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
            string fullPath = Path.Combine(folderPath, fileName);

            await using FileStream stream = new(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        private void DeleteImageFile(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return;

            string webRoot = environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string fullPath = Path.Combine(webRoot, "uploads", "sliders", fileName);
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

    }
}
