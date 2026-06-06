using NobetCizelgesi.Models;

namespace NobetCizelgesi.Services;

public interface IScheduleGeneratorService
{
    /// <summary>
    /// Belirtilen yıl ve ay için nöbet çizelgesi üretir.
    /// Varsa eski çizelgeyi siler, yeni oluşturur.
    /// </summary>
    Task<List<WorkSchedule>> GenerateAsync(int year, int month, int userId);
    Task<List<WorkSchedule>> GetScheduleAsync(int year, int month, int userId);
    Task DeleteScheduleAsync(int year, int month, int userId);
    Task<bool> IsPublicHolidayAsync(DateTime date, int userId);
}
