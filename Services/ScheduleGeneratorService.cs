using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Data;
using NobetCizelgesi.Models;

namespace NobetCizelgesi.Services;

public class ScheduleGeneratorService : IScheduleGeneratorService
{
    private readonly AppDbContext _db;

    public ScheduleGeneratorService(AppDbContext db)
    {
        _db = db;
    }

    // ─── Public API ─────────────────────────────────────────────────────────

    public async Task<List<WorkSchedule>> GenerateAsync(int year, int month, int userId)
    {
        // 1. Eski çizelgeyi sil
        await DeleteScheduleAsync(year, month, userId);

        // 2. Bağımlı verileri çek
        var settings   = await _db.GeneralSettings.FirstOrDefaultAsync(s => s.UserId == userId) ?? new GeneralSettings();
        var employees  = await _db.Employees.Where(e => e.UserId == userId && e.IsActive).OrderBy(e => e.Name).ToListAsync();
        var leaves     = await _db.LeaveRequests.Where(l => l.UserId == userId && l.Year == year && l.Month == month).ToListAsync();
        var mesaicis   = await _db.MesaiciAssignments.Where(m => m.UserId == userId && m.Year == year && m.Month == month).Select(m => m.EmployeeId).ToListAsync();
        var overtimes  = await _db.OvertimeAssignments.Where(o => o.UserId == userId && o.Year == year && o.Month == month).ToListAsync();
        var holidays   = await GetHolidayDatesAsync(year, userId);

        // Önceki ayın son gününde çalışan kişileri bul (kural: ayın son günü → 1. gün çalışmaz)
        var prevMonth  = month == 1 ? 12 : month - 1;
        var prevYear   = month == 1 ? year - 1 : year;
        var lastDayPrev= new DateTime(prevYear, prevMonth, DateTime.DaysInMonth(prevYear, prevMonth));
        var workedLastDay = await _db.WorkSchedules
            .Where(ws => ws.UserId == userId && ws.Date == lastDayPrev
                      && (ws.ShiftType == ShiftType.Shift_16_8 || ws.ShiftType == ShiftType.Shift_8_8
                          || ws.ShiftType == ShiftType.Shift_8_16 || ws.ShiftType == ShiftType.Shift_8_24))
            .Select(ws => ws.EmployeeId)
            .ToListAsync();

        // 3. Çizelgeyi oluştur
        var schedules = new List<WorkSchedule>();
        int daysInMonth = DateTime.DaysInMonth(year, month);

        // İzin günlerini hızlı erişim için set'e çevir: key = (employeeId, day)
        var leaveSet = BuildLeaveSet(leaves, year, month);

        // Saat sayacı (kişi başı toplam çalışma saati, eşit dağılım için)
        var hourCounts = employees.ToDictionary(e => e.Id, _ => 0);

        // "Bir sonraki gün izinli" seti: nöbet ertesi günü işaretlemek için
        var nobetErtesiSet = new HashSet<(int empId, int day)>();

        // Önceki ay son günü çalışanlar → bu ayın 1. günü çalışmaz
        foreach (var empId in workedLastDay)
            nobetErtesiSet.Add((empId, 1));

        // Hangi nöbet tipleri aktif?
        var activeNobetShifts = GetActiveNobetShifts(settings);

        // ── Gün gün ilerle ────────────────────────────────────────────────
        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(year, month, day);
            bool isWeekend  = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
            bool isHoliday  = holidays.Contains(date.Date);
            bool isWorkday  = !isWeekend && !isHoliday;

            foreach (var emp in employees)
            {
                bool onLeave       = leaveSet.Contains((emp.Id, day));
                bool isNobetErtesi = nobetErtesiSet.Contains((emp.Id, day));
                bool isMesaici     = mesaicis.Contains(emp.Id);

                ShiftType shift;

                if (onLeave)
                {
                    shift = ShiftType.Izin;
                }
                else if (isNobetErtesi)
                {
                    shift = ShiftType.NobetErtesi;
                }
                else if (isMesaici)
                {
                    // Mesaici: hafta içi çalışır, hafta sonu / tatil = Tatil
                    shift = isWorkday ? ShiftType.Mesai : ShiftType.Tatil;
                }
                else
                {
                    // Normal çalışan: hafta sonu / tatil boş
                    shift = isHoliday || isWeekend ? ShiftType.Tatil : ShiftType.Bos;
                }

                schedules.Add(new WorkSchedule
                {
                    EmployeeId = emp.Id,
                    Date       = date,
                    Year       = year,
                    Month      = month,
                    ShiftType  = shift
                });
            }
        }

        // ── Nöbet rotasyonu ataması (mesaici olmayanlar için) ──────────────
        if (activeNobetShifts.Count > 0)
        {
            var nobetEmployees = employees.Where(e => !mesaicis.Contains(e.Id)).ToList();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);
                bool isWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
                bool isHoliday = holidays.Contains(date.Date);

                // Her gün için nöbet tipi seç (aktif tipler arasında döngüsel)
                var chosenShift = activeNobetShifts[(day - 1) % activeNobetShifts.Count];

                // Nöbet atanacak kişi sayısı (ayardan)
                int slotsToFill = settings.NobetPerDay;
                int filled = 0;

                // Toplam saati en az olan, uygun kişileri sırala (saat bazlı eşitleme)
                var candidates = nobetEmployees
                    .Where(e =>
                    {
                        bool onLeave       = leaveSet.Contains((e.Id, day));
                        bool isNobetErtesi = nobetErtesiSet.Contains((e.Id, day));
                        return !onLeave && !isNobetErtesi;
                    })
                    .OrderBy(e => hourCounts[e.Id])
                    .ThenBy(e => e.Name)
                    .ToList();

                foreach (var candidate in candidates)
                {
                    if (filled >= slotsToFill) break;

                    // Mevcut satırı güncelle
                    var row = schedules.FirstOrDefault(s => s.EmployeeId == candidate.Id && s.Date.Day == day);
                    if (row != null && (row.ShiftType == ShiftType.Bos || row.ShiftType == ShiftType.Tatil))
                    {
                        row.ShiftType = chosenShift;
                        hourCounts[candidate.Id] += GetShiftHours(chosenShift);
                        filled++;

                        // Gece boyunca süren nöbet ise bir sonraki gün NobetErtesi
                        bool isOvernight = chosenShift == ShiftType.Shift_16_8
                                        || chosenShift == ShiftType.Shift_8_8
                                        || chosenShift == ShiftType.Shift_8_24;
                        if (isOvernight && day < daysInMonth)
                        {
                            nobetErtesiSet.Add((candidate.Id, day + 1));
                            var nextRow = schedules.FirstOrDefault(s => s.EmployeeId == candidate.Id && s.Date.Day == day + 1);
                            if (nextRow != null && (nextRow.ShiftType == ShiftType.Bos || nextRow.ShiftType == ShiftType.Tatil))
                                nextRow.ShiftType = ShiftType.NobetErtesi;
                        }
                    }
                }
            }
        }

        // ── Ek mesai (overtime) dağılımı ──────────────────────────────────
        ApplyOvertimeIntensity(schedules, overtimes, employees, year, month, holidays);

        // ── Çalışma alanı ataması ─────────────────────────────────────────
        var areas = await _db.WorkAreas
            .Where(a => a.UserId == userId && a.IsActive)
            .OrderBy(a => a.SortOrder).ThenBy(a => a.Name)
            .ToListAsync();

        // Sabit alanlı çalışanlar için hızlı erişim: employeeId → WorkArea
        var fixedAreaMap = employees
            .Where(e => e.FixedWorkAreaId.HasValue)
            .ToDictionary(
                e => e.Id,
                e => areas.FirstOrDefault(a => a.Id == e.FixedWorkAreaId));

        if (areas.Count > 0)
        {
            for (int day = 1; day <= daysInMonth; day++)
            {
                // O gün çalışan herkesi al (mesai veya nöbet vardiyası)
                var workingSlots = schedules
                    .Where(s => s.Date.Day == day && IsWorkingShift(s.ShiftType))
                    .OrderBy(s => s.EmployeeId)
                    .ToList();

                // Rotasyon için sadece sabit alanı olmayan slotları kullan
                var rotationSlots = workingSlots
                    .Where(s => !fixedAreaMap.ContainsKey(s.EmployeeId))
                    .ToList();

                // Sabit alanlı çalışanlara direkt ata
                foreach (var slot in workingSlots)
                {
                    if (fixedAreaMap.TryGetValue(slot.EmployeeId, out var fixedArea) && fixedArea != null)
                    {
                        slot.WorkAreaId    = fixedArea.Id;
                        slot.WorkAreaName  = fixedArea.Name;
                        slot.WorkAreaColor = fixedArea.Color;
                    }
                }

                // Geri kalanları rotasyonla ata
                for (int i = 0; i < rotationSlots.Count; i++)
                {
                    var area = areas[(i + day - 1) % areas.Count];
                    rotationSlots[i].WorkAreaId    = area.Id;
                    rotationSlots[i].WorkAreaName  = area.Name;
                    rotationSlots[i].WorkAreaColor = area.Color;
                }
            }
        }

        // ── Kaydet ───────────────────────────────────────────────────────
        foreach (var s in schedules) s.UserId = userId;
        _db.WorkSchedules.AddRange(schedules);
        await _db.SaveChangesAsync();

        return schedules;
    }

    public async Task<List<WorkSchedule>> GetScheduleAsync(int year, int month, int userId)
    {
        return await _db.WorkSchedules
            .Include(ws => ws.Employee)
            .Where(ws => ws.UserId == userId && ws.Year == year && ws.Month == month)
            .OrderBy(ws => ws.Employee.Name)
            .ThenBy(ws => ws.Date)
            .ToListAsync();
    }

    public async Task DeleteScheduleAsync(int year, int month, int userId)
    {
        var existing = _db.WorkSchedules.Where(ws => ws.UserId == userId && ws.Year == year && ws.Month == month);
        _db.WorkSchedules.RemoveRange(existing);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> IsPublicHolidayAsync(DateTime date, int userId)
    {
        var holidays = await GetHolidayDatesAsync(date.Year, userId);
        return holidays.Contains(date.Date);
    }

    // ─── Private Helpers ────────────────────────────────────────────────────

    private async Task<HashSet<DateTime>> GetHolidayDatesAsync(int year, int userId)
    {
        var all = await _db.PublicHolidays.Where(h => h.UserId == userId).ToListAsync();
        var result = new HashSet<DateTime>();
        foreach (var h in all)
        {
            if (h.IsRecurring)
                result.Add(new DateTime(year, h.Date.Month, h.Date.Day));
            else if (h.Date.Year == year)
                result.Add(h.Date.Date);
        }
        return result;
    }

    private static HashSet<(int, int)> BuildLeaveSet(List<LeaveRequest> leaves, int year, int month)
    {
        var set = new HashSet<(int, int)>();
        foreach (var leave in leaves)
        {
            var start = leave.StartDate < new DateTime(year, month, 1)
                ? new DateTime(year, month, 1)
                : leave.StartDate;
            var end = leave.EndDate > new DateTime(year, month, DateTime.DaysInMonth(year, month))
                ? new DateTime(year, month, DateTime.DaysInMonth(year, month))
                : leave.EndDate;

            for (var d = start; d <= end; d = d.AddDays(1))
                set.Add((leave.EmployeeId, d.Day));
        }
        return set;
    }

    private static bool IsWorkingShift(ShiftType s) =>
        s == ShiftType.Shift_8_16 || s == ShiftType.Shift_16_8 ||
        s == ShiftType.Shift_8_24 || s == ShiftType.Shift_8_8  ||
        s == ShiftType.Mesai;

    public static int GetShiftHours(ShiftType shift) => shift switch
    {
        ShiftType.Shift_8_16  => 8,
        ShiftType.Shift_16_8  => 16,
        ShiftType.Shift_8_24  => 16,
        ShiftType.Shift_8_8   => 24,
        ShiftType.Mesai       => 8,
        _                     => 0
    };

    private static List<ShiftType> GetActiveNobetShifts(GeneralSettings settings)
    {
        // Aktif olan TÜM vardiya tiplerini rotasyona dahil et
        var list = new List<ShiftType>();
        if (settings.EnableShift_8_16) list.Add(ShiftType.Shift_8_16);
        if (settings.EnableShift_16_8) list.Add(ShiftType.Shift_16_8);
        if (settings.EnableShift_8_24) list.Add(ShiftType.Shift_8_24);
        if (settings.EnableShift_8_8)  list.Add(ShiftType.Shift_8_8);
        return list;
    }

    /// <summary>
    /// Ek mesai yoğunluğuna göre, seçili çalışanlar için boş günlere mesai ekler.
    /// Az: haftada 1 ekstra, Orta: haftada 2 ekstra (yaklaşık).
    /// </summary>
    private static void ApplyOvertimeIntensity(
        List<WorkSchedule> schedules,
        List<OvertimeAssignment> overtimes,
        List<Employee> employees,
        int year, int month,
        HashSet<DateTime> holidays)
    {
        if (!overtimes.Any()) return;

        int daysInMonth = DateTime.DaysInMonth(year, month);

        foreach (var ot in overtimes)
        {
            int extraTarget = ot.Intensity == OvertimeIntensity.Az ? 2 : 4; // aylık ek gün hedefi
            int addedCount  = 0;

            for (int day = 1; day <= daysInMonth && addedCount < extraTarget; day++)
            {
                var date    = new DateTime(year, month, day);
                bool isWork = date.DayOfWeek != DayOfWeek.Saturday
                           && date.DayOfWeek != DayOfWeek.Sunday
                           && !holidays.Contains(date.Date);

                if (!isWork) continue;

                var row = schedules.FirstOrDefault(s => s.EmployeeId == ot.EmployeeId && s.Date.Day == day);
                if (row != null && row.ShiftType == ShiftType.Bos)
                {
                    row.ShiftType = ShiftType.Mesai;
                    row.Notes     = "Ek Mesai";
                    addedCount++;
                }
            }
        }
    }
}
