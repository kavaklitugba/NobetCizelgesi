using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Data;
using NobetCizelgesi.Models;

namespace NobetCizelgesi.Controllers;

public class SettingsController : BaseController
{
    private readonly AppDbContext _db;

    public SettingsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Settings
    public async Task<IActionResult> Index()
    {
        int uid = CurrentUserId;
        var settings = await _db.GeneralSettings.FirstOrDefaultAsync(s => s.UserId == uid)
                       ?? new GeneralSettings { UserId = uid };
        var holidays = await _db.PublicHolidays
            .Where(h => h.UserId == uid)
            .OrderBy(h => h.Date.Month).ThenBy(h => h.Date.Day).ToListAsync();
        var workAreas = await _db.WorkAreas
            .Where(a => a.UserId == uid)
            .OrderBy(a => a.SortOrder).ThenBy(a => a.Name).ToListAsync();
        ViewBag.Holidays  = holidays;
        ViewBag.WorkAreas = workAreas;
        return View(settings);
    }

    // POST: /Settings/Save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save()
    {
        int uid = CurrentUserId;

        // Checkbox'ları form'dan elle oku (hidden+checkbox çifti: son gelen "true" kazanır)
        bool shift8_16  = Request.Form["EnableShift_8_16"].Contains("true");
        bool shift16_8  = Request.Form["EnableShift_16_8"].Contains("true");
        bool shift8_24  = Request.Form["EnableShift_8_24"].Contains("true");
        bool shift8_8   = Request.Form["EnableShift_8_8"].Contains("true");
        int  minHours   = int.TryParse(Request.Form["MinWorkingHours"], out var mh) ? mh : 0;
        int  nobetPerDay= int.TryParse(Request.Form["NobetPerDay"],      out var np) ? np : 1;

        var existing = await _db.GeneralSettings.FirstOrDefaultAsync(s => s.UserId == uid);
        if (existing == null)
        {
            _db.GeneralSettings.Add(new GeneralSettings
            {
                UserId           = uid,
                EnableShift_8_16 = shift8_16,
                EnableShift_16_8 = shift16_8,
                EnableShift_8_24 = shift8_24,
                EnableShift_8_8  = shift8_8,
                MinWorkingHours  = minHours,
                NobetPerDay      = nobetPerDay
            });
        }
        else
        {
            existing.EnableShift_8_16 = shift8_16;
            existing.EnableShift_16_8 = shift16_8;
            existing.EnableShift_8_24 = shift8_24;
            existing.EnableShift_8_8  = shift8_8;
            existing.MinWorkingHours  = minHours;
            existing.NobetPerDay      = nobetPerDay;
        }
        await _db.SaveChangesAsync();
        TempData["Success"] = "Genel ayarlar kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Settings/AddHoliday
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddHoliday(PublicHoliday model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Lütfen tüm alanları doldurun.";
            return RedirectToAction(nameof(Index));
        }
        model.UserId = CurrentUserId;
        _db.PublicHolidays.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Resmi tatil eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Settings/DeleteHoliday/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHoliday(int id)
    {
        var h = await _db.PublicHolidays
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);
        if (h != null)
        {
            _db.PublicHolidays.Remove(h);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Tatil silindi.";
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Settings/AddWorkArea
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddWorkArea(string name, string color)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Alan adı boş olamaz.";
            return RedirectToAction(nameof(Index));
        }
        int uid = CurrentUserId;
        int maxOrder = await _db.WorkAreas.Where(a => a.UserId == uid)
                           .MaxAsync(a => (int?)a.SortOrder) ?? 0;
        _db.WorkAreas.Add(new WorkArea
        {
            UserId    = uid,
            Name      = name.Trim(),
            Color     = string.IsNullOrWhiteSpace(color) ? "#6c757d" : color,
            IsActive  = true,
            SortOrder = maxOrder + 1
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = $"'{name}' alanı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Settings/DeleteWorkArea/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteWorkArea(int id)
    {
        var area = await _db.WorkAreas
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == CurrentUserId);
        if (area != null)
        {
            _db.WorkAreas.Remove(area);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Çalışma alanı silindi.";
        }
        return RedirectToAction(nameof(Index));
    }
}
