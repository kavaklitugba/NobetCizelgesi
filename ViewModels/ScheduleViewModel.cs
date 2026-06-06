using NobetCizelgesi.Models;
using NobetCizelgesi.Services;

namespace NobetCizelgesi.ViewModels;

public class ScheduleViewModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy",
        new System.Globalization.CultureInfo("tr-TR"));

    public List<Employee> Employees { get; set; } = new();
    public List<WorkSchedule> Schedules { get; set; } = new();
    public List<LeaveRequest> Leaves { get; set; } = new();
    public List<MesaiciAssignment> Mesaiciler { get; set; } = new();
    public List<OvertimeAssignment> Overtimes { get; set; } = new();
    public bool IsGenerated => Schedules.Any();

    /// <summary>Ayarlardan gelen aylık normal çalışma saati (bu saatin üzeri ek mesai)</summary>
    public int NormalMonthlyHours { get; set; } = 160;

    // Helper: belirli çalışan + gün için çizelge satırı
    public WorkSchedule? GetSchedule(int employeeId, int day)
        => Schedules.FirstOrDefault(s => s.EmployeeId == employeeId && s.Date.Day == day);

    public int DaysInMonth => DateTime.DaysInMonth(Year, Month);

    // ── Kişi bazlı istatistik ─────────────────────────────────────────────
    public int GetNobetCount(int employeeId)
        => Schedules.Count(s => s.EmployeeId == employeeId
            && (s.ShiftType == ShiftType.Shift_16_8 || s.ShiftType == ShiftType.Shift_8_8
             || s.ShiftType == ShiftType.Shift_8_16 || s.ShiftType == ShiftType.Shift_8_24));

    public int GetMesaiCount(int employeeId)
        => Schedules.Count(s => s.EmployeeId == employeeId && s.ShiftType == ShiftType.Mesai);

    public int GetLeaveCount(int employeeId)
        => Schedules.Count(s => s.EmployeeId == employeeId && s.ShiftType == ShiftType.Izin);

    /// <summary>Kişinin o ay toplam çalıştığı saat</summary>
    public int GetTotalHours(int employeeId)
        => Schedules
            .Where(s => s.EmployeeId == employeeId)
            .Sum(s => ScheduleGeneratorService.GetShiftHours(s.ShiftType));

    /// <summary>Normal aylık saatin üzerindeki kısım = ek mesai saati</summary>
    public int GetOvertimeHours(int employeeId)
        => Math.Max(0, GetTotalHours(employeeId) - NormalMonthlyHours);
}

public class MonthlySetupViewModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy",
        new System.Globalization.CultureInfo("tr-TR"));

    public List<Employee> AllEmployees { get; set; } = new();
    public List<int> SelectedMesaiciIds { get; set; } = new();
    public List<OvertimeInput> OvertimeInputs { get; set; } = new();
    public List<LeaveInput> LeaveInputs { get; set; } = new();
}

public class OvertimeInput
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public OvertimeIntensity Intensity { get; set; } = OvertimeIntensity.Orta;
}

public class LeaveInput
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Notes { get; set; }
}
