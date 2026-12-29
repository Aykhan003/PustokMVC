using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Areas.Manage.Dtos.SettingDtos;
using PustokApp.Data;
using PustokApp.Models;

namespace PustokApp.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(Roles = "Admin")]
public class SettingController(PustokDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var settings = await context.Settings
            .AsNoTracking()
            .Select(s => new SettingListDto
            {
                Key = s.Key,
                Value = s.Value
            })
            .ToListAsync();

        return View(settings);
    }

    public async Task<IActionResult> Detail(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return BadRequest();

        var setting = await context.Settings
            .AsNoTracking()
            .Where(s => s.Key == key)
            .Select(s => new SettingListDto
            {
                Key = s.Key,
                Value = s.Value
            })
            .FirstOrDefaultAsync();

        if (setting == null)
            return NotFound();

        return PartialView("_SettingDetailPartial", setting);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SettingCreateDto settingCreateDto)
    {
        if (!ModelState.IsValid)
            return View(settingCreateDto);

        var exists = await context.Settings.AnyAsync(s => s.Key == settingCreateDto.Key);
        if (exists)
        {
            ModelState.AddModelError(nameof(SettingCreateDto.Key), "This key already exists.");
            return View(settingCreateDto);
        }

        var setting = new Setting
        {
            Key = settingCreateDto.Key,
            Value = settingCreateDto.Value
        };

        await context.Settings.AddAsync(setting);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return BadRequest();

        var setting = await context.Settings.FindAsync(key);
        if (setting == null)
            return NotFound();

        var settingUpdateDto = new SettingUpdateDto
        {
            Key = setting.Key,
            Value = setting.Value
        };

        return View(settingUpdateDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(SettingUpdateDto settingUpdateDto)
    {
        if (!ModelState.IsValid)
            return View(settingUpdateDto);

        var existing = await context.Settings.FindAsync(settingUpdateDto.Key);
        if (existing == null)
            return NotFound();

        existing.Value = settingUpdateDto.Value;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return BadRequest();

        var setting = await context.Settings.FindAsync(key);
        if (setting == null)
            return NotFound();

        context.Settings.Remove(setting);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
