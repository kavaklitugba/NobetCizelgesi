using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

public class Employee
{
    public int Id { get; set; }

    // Multi-tenant: hangi kullanıcıya ait
    public int UserId { get; set; }
    public AppUser? User { get; set; }

    /// <summary>Sabit çalışma alanı — null ise rotasyonla atanır</summary>
    public int? FixedWorkAreaId { get; set; }
    public string? FixedWorkAreaName { get; set; } // Gösterim için denormalize

    [Required(ErrorMessage = "İsim zorunludur")]
    [StringLength(100, ErrorMessage = "İsim en fazla 100 karakter olabilir")]
    [Display(Name = "Ad Soyad")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Unvan")]
    [StringLength(50)]
    public string? Title { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public ICollection<WorkSchedule>? Schedules { get; set; }
    public ICollection<LeaveRequest>? LeaveRequests { get; set; }
    public ICollection<OvertimeAssignment>? OvertimeAssignments { get; set; }
    public ICollection<MesaiciAssignment>? MesaiciAssignments { get; set; }
}
