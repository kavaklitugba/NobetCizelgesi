namespace NobetCizelgesi.Models;

/// <summary>
/// Aylık mesaici (düzenli hafta içi çalışan) ataması
/// </summary>
public class MesaiciAssignment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }

    public string EmployeeName => Employee?.Name ?? "";
}
