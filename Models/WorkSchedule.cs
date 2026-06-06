namespace NobetCizelgesi.Models;

public class WorkSchedule
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTime Date { get; set; }
    public ShiftType ShiftType { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }

    public string? Notes { get; set; }

    /// <summary>Çalışma alanı (ör: MR, Röntgen, Yeşil Alan) — üretim sırasında atanır</summary>
    public int? WorkAreaId { get; set; }
    public string? WorkAreaName { get; set; }  // Tarihsel görüntü için denormalize saklanır
    public string? WorkAreaColor { get; set; } // Rengi de sakla

    // Bu nöbet "16-8" veya "8-8" ise bir sonraki gün NobetErtesi olur
    public bool IsOvernightShift =>
        ShiftType == ShiftType.Shift_16_8 || ShiftType == ShiftType.Shift_8_8;
}
