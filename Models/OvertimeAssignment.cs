using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

/// <summary>
/// Aylık ek mesai ataması: Kim, ne yoğunlukta ek mesai yapacak
/// </summary>
public class OvertimeAssignment
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Required]
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }

    [Display(Name = "Yoğunluk")]
    public OvertimeIntensity Intensity { get; set; } = OvertimeIntensity.Az;

    public string EmployeeName => Employee?.Name ?? "";
}
