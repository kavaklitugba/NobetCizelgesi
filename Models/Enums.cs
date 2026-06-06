namespace NobetCizelgesi.Models;

public enum ShiftType
{
    Bos = 0,         // Boş / Atanmamış
    Shift_8_16 = 1,  // Sabah 08:00 - 16:00
    Shift_16_8 = 2,  // Akşam 16:00 - 08:00 (Nöbet)
    Shift_8_24 = 3,  // Uzatılmış 08:00 - 24:00
    Shift_8_8 = 4,   // 24 Saatlik 08:00 - 08:00 (Nöbet)
    Mesai = 5,       // Mesai (Hafta içi)
    Izin = 6,        // İzin
    NobetErtesi = 7, // Nöbet sonrası dinlenme
    Tatil = 8        // Resmi tatil / Hafta sonu
}

public enum LeaveType
{
    Sua = 0,      // Şua izni
    Nikah = 1,    // Nikah izni
    Olum = 2,     // Ölüm izni
    Hastalik = 3, // Hastalık izni
    Yillik = 4    // Yıllık izin
}

public enum OvertimeIntensity
{
    Az = 0,   // Az yoğunluklu
    Orta = 1  // Orta yoğunluklu
}
