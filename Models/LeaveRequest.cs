using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

public class LeaveRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Required]
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    [Required(ErrorMessage = "İzin türü seçiniz")]
    [Display(Name = "İzin Türü")]
    public LeaveType LeaveType { get; set; }

    [Required(ErrorMessage = "Başlangıç tarihi zorunludur")]
    [Display(Name = "Başlangıç Tarihi")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Bitiş tarihi zorunludur")]
    [Display(Name = "Bitiş Tarihi")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }

    [Display(Name = "Açıklama")]
    [StringLength(500)]
    public string? Notes { get; set; }

    public string EmployeeName => Employee?.Name ?? "";
}
