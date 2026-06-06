using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

public class PublicHoliday
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Açıklama zorunludur")]
    [StringLength(200)]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Her Yıl Tekrar Et")]
    public bool IsRecurring { get; set; } = true;
}
