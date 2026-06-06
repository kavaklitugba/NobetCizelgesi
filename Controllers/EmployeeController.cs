using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Data;
using NobetCizelgesi.Models;

namespace NobetCizelgesi.Controllers;

public class EmployeeController : BaseController
{
    private readonly AppDbContext _db;

    public EmployeeController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Employee
    public async Task<IActionResult> Index()
    {
        int uid = CurrentUserId;
        var employees = await _db.Employees
            .Where(e => e.UserId == uid)
            .OrderBy(e => e.Id).ToListAsync();
        var workAreas = await _db.WorkAreas
            .Where(a => a.UserId == uid && a.IsActive)
            .OrderBy(a => a.SortOrder).ThenBy(a => a.Name).ToListAsync();
        ViewBag.WorkAreas = workAreas;
        return View(employees);
    }

    // POST: /Employee/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Lütfen tüm alanları doldurun.";
            return RedirectToAction(nameof(Index));
        }

        // Sabit alan adını doldur
        if (model.FixedWorkAreaId.HasValue)
        {
            var area = await _db.WorkAreas.FindAsync(model.FixedWorkAreaId.Value);
            model.FixedWorkAreaName = area?.Name;
        }
        else
        {
            model.FixedWorkAreaName = null;
        }

        model.UserId    = CurrentUserId;
        model.CreatedAt = DateTime.Now;
        _db.Employees.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{model.Name} başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Employee/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Employee model)
    {
        var emp = await _db.Employees
            .FirstOrDefaultAsync(e => e.Id == model.Id && e.UserId == CurrentUserId);
        if (emp == null) return NotFound();

        emp.Name     = model.Name;
        emp.Title    = model.Title;
        emp.IsActive = model.IsActive;

        // Sabit alan güncelle
        if (model.FixedWorkAreaId.HasValue && model.FixedWorkAreaId.Value != 0)
        {
            var area = await _db.WorkAreas.FindAsync(model.FixedWorkAreaId.Value);
            emp.FixedWorkAreaId   = model.FixedWorkAreaId;
            emp.FixedWorkAreaName = area?.Name;
        }
        else
        {
            emp.FixedWorkAreaId   = null;
            emp.FixedWorkAreaName = null;
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Çalışan bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Employee/ToggleActive/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var emp = await _db.Employees
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == CurrentUserId);
        if (emp == null) return NotFound();

        emp.IsActive = !emp.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{emp.Name} {(emp.IsActive ? "aktif" : "pasif")} yapıldı.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Employee/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await _db.Employees
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == CurrentUserId);
        if (emp == null) return NotFound();

        _db.Employees.Remove(emp);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{emp.Name} silindi.";
        return RedirectToAction(nameof(Index));
    }
}
