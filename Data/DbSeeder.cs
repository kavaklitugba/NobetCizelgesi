using Microsoft.AspNetCore.Identity;
using NobetCizelgesi.Models;

namespace NobetCizelgesi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Demo admin kullanıcı yoksa oluştur
        if (!db.AppUsers.Any())
        {
            var hasher = new PasswordHasher<AppUser>();
            var admin = new AppUser
            {
                Username     = "admin",
                HospitalName = "Demo Hastane",
                IsAdmin      = true,
                IsActive     = true,
                CreatedAt    = DateTime.Now
            };
            admin.PasswordHash = hasher.HashPassword(admin, "admin123");
            db.AppUsers.Add(admin);
            db.SaveChanges();

            // Admin için genel ayarlar
            db.GeneralSettings.Add(new GeneralSettings
            {
                UserId           = admin.Id,
                EnableShift_8_16 = true,
                EnableShift_16_8 = true,
                EnableShift_8_24 = false,
                EnableShift_8_8  = false,
                MinWorkingHours  = 0,
                NobetPerDay      = 1
            });

            // Admin için Türkiye resmi tatilleri
            SeedHolidays(db, admin.Id);
            db.SaveChanges();
        }
    }

    public static void SeedHolidays(AppDbContext db, int userId)
    {
        var holidays = new List<PublicHoliday>
        {
            new() { UserId = userId, Date = new DateTime(2025, 1,  1),  Description = "Yılbaşı",                                 IsRecurring = true },
            new() { UserId = userId, Date = new DateTime(2025, 4, 23),  Description = "Ulusal Egemenlik ve Çocuk Bayramı",        IsRecurring = true },
            new() { UserId = userId, Date = new DateTime(2025, 5,  1),  Description = "Emek ve Dayanışma Günü",                  IsRecurring = true },
            new() { UserId = userId, Date = new DateTime(2025, 5, 19),  Description = "Atatürk'ü Anma, Gençlik ve Spor Bayramı", IsRecurring = true },
            new() { UserId = userId, Date = new DateTime(2025, 7, 15),  Description = "Demokrasi ve Millî Birlik Günü",          IsRecurring = true },
            new() { UserId = userId, Date = new DateTime(2025, 8, 30),  Description = "Zafer Bayramı",                          IsRecurring = true },
            new() { UserId = userId, Date = new DateTime(2025, 10, 29), Description = "Cumhuriyet Bayramı",                     IsRecurring = true },
        };
        db.PublicHolidays.AddRange(holidays);
    }
}
