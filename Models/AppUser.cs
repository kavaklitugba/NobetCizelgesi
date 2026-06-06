using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(150)]
    [Display(Name = "Kurum / Birim Adı")]
    public string HospitalName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Email { get; set; }

    public bool IsAdmin { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
