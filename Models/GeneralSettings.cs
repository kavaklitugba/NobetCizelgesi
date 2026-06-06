using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

public class GeneralSettings
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Display(Name = "08:00 - 16:00 vardiyası aktif")]
    public bool EnableShift_8_16 { get; set; } = true;

    [Display(Name = "16:00 - 08:00 nöbet aktif")]
    public bool EnableShift_16_8 { get; set; } = true;

    [Display(Name = "08:00 - 24:00 vardiyası aktif")]
    public bool EnableShift_8_24 { get; set; } = false;

    [Display(Name = "08:00 - 08:00 (24 saat) nöbet aktif")]
    public bool EnableShift_8_8 { get; set; } = false;

    [Display(Name = "Minimum Aylık Çalışma Saati")]
    [Range(0, 744)]
    public int MinWorkingHours { get; set; } = 0;

    // Nöbet tipinde kaç kişi eş zamanlı olur (günde)
    [Display(Name = "Günlük Nöbet Kişi Sayısı")]
    [Range(1, 10)]
    public int NobetPerDay { get; set; } = 1;
}
