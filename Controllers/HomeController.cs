using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Data;

namespace NobetCizelgesi.Controllers;

public class HomeController : BaseController
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        int uid = CurrentUserId;
        var now = DateTime.Now;

        ViewBag.EmployeeCount      = await _db.Employees.CountAsync(e => e.UserId == uid && e.IsActive);
        ViewBag.CurrentYear        = now.Year;
        ViewBag.CurrentMonth       = now.Month;
        ViewBag.MonthName          = now.ToString("MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));
        ViewBag.HospitalName       = CurrentHospitalName;
        ViewBag.HasCurrentSchedule = await _db.WorkSchedules
            .AnyAsync(ws => ws.UserId == uid && ws.Year == now.Year && ws.Month == now.Month);

        var culture = new System.Globalization.CultureInfo("tr-TR");
        var months = new List<object>();
        for (int i = 0; i < 6; i++)
        {
            var d = now.AddMonths(-i);
            bool has = await _db.WorkSchedules
                .AnyAsync(ws => ws.UserId == uid && ws.Year == d.Year && ws.Month == d.Month);
            months.Add(new
            {
                Year        = d.Year,
                Month       = d.Month,
                Name        = d.ToString("MMMM yyyy", culture),
                HasSchedule = has
            });
        }
        ViewBag.RecentMonths = months;

        return View();
    }
}
