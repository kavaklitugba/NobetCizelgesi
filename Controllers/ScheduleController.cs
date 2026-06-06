using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Data;
using NobetCizelgesi.Models;
using NobetCizelgesi.Services;
using NobetCizelgesi.ViewModels;

namespace NobetCizelgesi.Controllers;

public class ScheduleController : BaseController
{
    private readonly AppDbContext _db;
    private readonly IScheduleGeneratorService _generator;

    public ScheduleController(AppDbContext db, IScheduleGeneratorService generator)
    {
        _db = db;
        _generator = generator;
    }

    // GET: /Schedule  → yönlendir cari aya
    public IActionResult Index()
    {
        var now = DateTime.Now;
        return RedirectToAction(nameof(Setup), new { year = now.Year, month = now.Month });
    }

    // GET: /Schedule/Setup?year=2025&month=5
    // Aylık ayarlar ekranı (izinler, mesaiciler, ek mesai)
    public async Task<IActionResult> Setup(int year, int month)
    {
        int uid = CurrentUserId;
        var employees = await _db.Employees
            .Where(e => e.UserId == uid && e.IsActive).OrderBy(e => e.Name).ToListAsync();

        var selectedMesaicis = await _db.MesaiciAssignments
            .Where(m => m.UserId == uid && m.Year == year && m.Month == month)
            .Select(m => m.EmployeeId)
            .ToListAsync();

        var overtimes = await _db.OvertimeAssignments
            .Where(o => o.UserId == uid && o.Year == year && o.Month == month)
            .ToListAsync();

        var leaves = await _db.LeaveRequests
            .Where(l => l.UserId == uid && l.Year == year && l.Month == month)
            .Include(l => l.Employee)
            .ToListAsync();

        var vm = new MonthlySetupViewModel
        {
            Year  = year,
            Month = month,
            AllEmployees      = employees,
            SelectedMesaiciIds = selectedMesaicis,
            OvertimeInputs    = employees.Select(e => new OvertimeInput
            {
                EmployeeId   = e.Id,
                EmployeeName = e.Name,
                IsSelected   = overtimes.Any(o => o.EmployeeId == e.Id),
                Intensity    = overtimes.FirstOrDefault(o => o.EmployeeId == e.Id)?.Intensity ?? OvertimeIntensity.Orta
            }).ToList(),
            LeaveInputs = leaves.Select(l => new LeaveInput
            {
                Id           = l.Id,
                EmployeeId   = l.EmployeeId,
                EmployeeName = l.Employee.Name,
                LeaveType    = l.LeaveType,
                StartDate    = l.StartDate,
                EndDate      = l.EndDate,
                Notes        = l.Notes
            }).ToList()
        };

        return View(vm);
    }

    // POST: /Schedule/SaveSetup
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSetup(int year, int month,
        List<int> mesaiciIds,
        List<int> overtimeEmpIds,
        List<OvertimeIntensity> overtimeIntensities)
    {
        int uid = CurrentUserId;
        // ── Mesaici atamaları ──────────────────────────────────────────
        var oldMesaici = _db.MesaiciAssignments.Where(m => m.UserId == uid && m.Year == year && m.Month == month);
        _db.MesaiciAssignments.RemoveRange(oldMesaici);

        foreach (var id in mesaiciIds.Distinct())
        {
            _db.MesaiciAssignments.Add(new MesaiciAssignment
            {
                UserId = uid, EmployeeId = id, Year = year, Month = month
            });
        }

        // ── Ek mesai atamaları ─────────────────────────────────────────
        var oldOvertime = _db.OvertimeAssignments.Where(o => o.UserId == uid && o.Year == year && o.Month == month);
        _db.OvertimeAssignments.RemoveRange(oldOvertime);

        for (int i = 0; i < overtimeEmpIds.Count; i++)
        {
            _db.OvertimeAssignments.Add(new OvertimeAssignment
            {
                UserId     = uid,
                EmployeeId = overtimeEmpIds[i],
                Year       = year,
                Month      = month,
                Intensity  = i < overtimeIntensities.Count ? overtimeIntensities[i] : OvertimeIntensity.Orta
            });
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Aylık ayarlar kaydedildi.";
        return RedirectToAction(nameof(Setup), new { year, month });
    }

    // POST: /Schedule/AddLeave
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLeave(LeaveRequest model)
    {
        model.UserId = CurrentUserId;
        model.Year   = model.StartDate.Year;
        model.Month  = model.StartDate.Month;
        _db.LeaveRequests.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "İzin kaydı eklendi.";
        return RedirectToAction(nameof(Setup), new { year = model.Year, month = model.Month });
    }

    // POST: /Schedule/DeleteLeave/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLeave(int id, int year, int month)
    {
        var leave = await _db.LeaveRequests.FindAsync(id);
        if (leave != null)
        {
            _db.LeaveRequests.Remove(leave);
            await _db.SaveChangesAsync();
            TempData["Success"] = "İzin kaydı silindi.";
        }
        return RedirectToAction(nameof(Setup), new { year, month });
    }

    // POST: /Schedule/Generate
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(int year, int month)
    {
        await _generator.GenerateAsync(year, month, CurrentUserId);
        TempData["Success"] = "Çizelge başarıyla oluşturuldu!";
        return RedirectToAction(nameof(View), new { year, month });
    }

    // GET: /Schedule/View?year=2025&month=5
    public async Task<IActionResult> View(int year, int month)
    {
        int uid = CurrentUserId;
        var employees = await _db.Employees.Where(e => e.UserId == uid && e.IsActive).OrderBy(e => e.Name).ToListAsync();
        var schedules = await _generator.GetScheduleAsync(year, month, uid);
        var leaves    = await _db.LeaveRequests.Where(l => l.UserId == uid && l.Year == year && l.Month == month).ToListAsync();
        var mesaicis  = await _db.MesaiciAssignments.Where(m => m.UserId == uid && m.Year == year && m.Month == month).ToListAsync();
        var overtimes = await _db.OvertimeAssignments.Where(o => o.UserId == uid && o.Year == year && o.Month == month).ToListAsync();

        var vm = new ScheduleViewModel
        {
            Year      = year,
            Month     = month,
            Employees = employees,
            Schedules = schedules,
            Leaves    = leaves,
            Mesaiciler = mesaicis,
            Overtimes = overtimes
        };

        return View(vm);
    }

    // GET: /Schedule/Previous
    public async Task<IActionResult> Previous()
    {
        int uid = CurrentUserId;
        var months = await _db.WorkSchedules
            .Where(ws => ws.UserId == uid)
            .GroupBy(ws => new { ws.Year, ws.Month })
            .Select(g => new { g.Key.Year, g.Key.Month })
            .OrderByDescending(g => g.Year).ThenByDescending(g => g.Month)
            .ToListAsync();

        var list = months.Select(m => new
        {
            m.Year,
            m.Month,
            Name = new DateTime(m.Year, m.Month, 1).ToString("MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR"))
        }).ToList<dynamic>();

        return View(list);
    }

    // GET: /Schedule/Export?year=2025&month=5
    public async Task<IActionResult> Export(int year, int month)
    {
        int uid2 = CurrentUserId;
        var employees = await _db.Employees.Where(e => e.UserId == uid2 && e.IsActive).OrderBy(e => e.Name).ToListAsync();
        var schedules = await _generator.GetScheduleAsync(year, month, uid2);
        int daysInMonth = DateTime.DaysInMonth(year, month);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Nöbet Çizelgesi");

        // ── Başlık ───────────────────────────────────────────────────────
        var monthName = new DateTime(year, month, 1).ToString("MMMM yyyy",
            new System.Globalization.CultureInfo("tr-TR"));
        var titleCell = ws.Cell(1, 1);
        titleCell.Value = $"NÖBET ÇİZELGESİ - {monthName.ToUpperInvariant()}";
        ws.Range(1, 1, 1, daysInMonth + 2).Merge();
        titleCell.Style.Font.Bold = true;
        titleCell.Style.Font.FontSize = 14;
        titleCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        titleCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1565c0");
        titleCell.Style.Font.FontColor = XLColor.White;

        // ── Gün başlıkları ────────────────────────────────────────────
        var headerRow = ws.Row(2);
        ws.Cell(2, 1).Value = "Ad Soyad";
        ws.Cell(2, 1).Style.Font.Bold = true;

        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(year, month, day);
            var cell = ws.Cell(2, day + 1);
            cell.Value = $"{day}\n{GetDayAbbr(date.DayOfWeek)}";
            cell.Style.Font.Bold = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.WrapText = true;

            bool isWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
            cell.Style.Fill.BackgroundColor = isWeekend
                ? XLColor.FromHtml("#e3f2fd")
                : XLColor.FromHtml("#bbdefb");
        }

        ws.Cell(2, daysInMonth + 2).Value = "Nöbet\nSayısı";
        ws.Cell(2, daysInMonth + 2).Style.Font.Bold = true;
        ws.Cell(2, daysInMonth + 2).Style.Alignment.WrapText = true;

        // ── Çalışan satırları ─────────────────────────────────────────
        for (int row = 0; row < employees.Count; row++)
        {
            var emp = employees[row];
            int excelRow = row + 3;
            ws.Cell(excelRow, 1).Value = emp.Name;
            ws.Cell(excelRow, 1).Style.Font.Bold = true;

            int nobetCount = 0;

            for (int day = 1; day <= daysInMonth; day++)
            {
                var sched = schedules.FirstOrDefault(s => s.EmployeeId == emp.Id && s.Date.Day == day);
                var cell  = ws.Cell(excelRow, day + 1);

                if (sched == null) continue;

                var (label, color) = GetShiftDisplay(sched.ShiftType);
                cell.Value = label;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml(color);

                if (sched.ShiftType == ShiftType.Shift_16_8 || sched.ShiftType == ShiftType.Shift_8_8
                 || sched.ShiftType == ShiftType.Shift_8_16 || sched.ShiftType == ShiftType.Shift_8_24)
                    nobetCount++;
            }

            ws.Cell(excelRow, daysInMonth + 2).Value = nobetCount;
            ws.Cell(excelRow, daysInMonth + 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(excelRow, daysInMonth + 2).Style.Font.Bold = true;
        }

        // ── Renk açıklaması ───────────────────────────────────────────
        int legendRow = employees.Count + 4;
        ws.Cell(legendRow, 1).Value = "Renk Açıklaması:";
        ws.Cell(legendRow, 1).Style.Font.Bold = true;

        var legends = new[]
        {
            ("8-16", "#90caf9"), ("16-8 (Nöbet)", "#1565c0"), ("8-24", "#ffb74d"),
            ("8-8 (24s)", "#ef9a9a"), ("Mesai", "#a5d6a7"), ("İzin", "#fff59d"),
            ("Nöbet Ertesi", "#e0e0e0"), ("Tatil", "#f8f9fa")
        };

        for (int i = 0; i < legends.Length; i++)
        {
            var (lbl, clr) = legends[i];
            var lc = ws.Cell(legendRow, i + 2);
            lc.Value = lbl;
            lc.Style.Fill.BackgroundColor = XLColor.FromHtml(clr);
            lc.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            lc.Style.Font.Bold = true;
            if (clr == "#1565c0") lc.Style.Font.FontColor = XLColor.White;
        }

        // ── Boyutlandırma ─────────────────────────────────────────────
        ws.Column(1).Width = 22;
        for (int c = 2; c <= daysInMonth + 1; c++) ws.Column(c).Width = 5;
        ws.Column(daysInMonth + 2).Width = 8;
        ws.Rows(3, employees.Count + 2).Height = 20;

        // Kenarlıklar
        var tableRange = ws.Range(2, 1, employees.Count + 2, daysInMonth + 2);
        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
        tableRange.Style.Border.InsideBorder  = XLBorderStyleValues.Thin;

        // ── İndir ────────────────────────────────────────────────────
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        ms.Seek(0, SeekOrigin.Begin);

        var fileName = $"NovetCizelgesi_{year}_{month:D2}.xlsx";
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    // POST: /Schedule/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int year, int month)
    {
        await _generator.DeleteScheduleAsync(year, month, CurrentUserId);
        TempData["Success"] = "Çizelge silindi.";
        return RedirectToAction(nameof(Setup), new { year, month });
    }

    // ─── Helpers ─────────────────────────────────────────────────────────

    private static string GetDayAbbr(DayOfWeek dow) => dow switch
    {
        DayOfWeek.Monday    => "Pt",
        DayOfWeek.Tuesday   => "Sa",
        DayOfWeek.Wednesday => "Ça",
        DayOfWeek.Thursday  => "Pe",
        DayOfWeek.Friday    => "Cu",
        DayOfWeek.Saturday  => "Ct",
        DayOfWeek.Sunday    => "Pz",
        _ => ""
    };

    private static (string label, string color) GetShiftDisplay(ShiftType s) => s switch
    {
        ShiftType.Shift_8_16  => ("8-16",    "#90caf9"),
        ShiftType.Shift_16_8  => ("16-8",    "#1565c0"),
        ShiftType.Shift_8_24  => ("8-24",    "#ffb74d"),
        ShiftType.Shift_8_8   => ("8-8",     "#ef9a9a"),
        ShiftType.Mesai       => ("M",        "#a5d6a7"),
        ShiftType.Izin        => ("İ",        "#fff59d"),
        ShiftType.NobetErtesi => ("NE",       "#e0e0e0"),
        ShiftType.Tatil       => ("T",        "#f8f9fa"),
        _                     => ("",         "#ffffff")
    };
}
