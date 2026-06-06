using System.ComponentModel.DataAnnotations;

namespace NobetCizelgesi.Models;

/// <summary>
/// Birime ait çalışma alanı tanımı (ör: MR, Röntgen, Tomografi / Yeşil Alan, Sarı Alan...)
/// </summary>
public class WorkArea
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gösterim rengi (CSS hex, ör: #0ea5e9)</summary>
    [StringLength(20)]
    public string Color { get; set; } = "#6c757d";

    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}
