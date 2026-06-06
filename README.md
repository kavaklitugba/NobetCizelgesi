# 🏥 Nöbet Çizelgesi — Kurulum ve Kullanım Kılavuzu

Sağlık çalışanları için otomatik nöbet çizelgesi oluşturma web uygulaması.

---

## Özellikler

- **Çalışan yönetimi** — ad, unvan, aktif/pasif durumu
- **Aylık mesaici seçimi** — birden fazla mesaici desteklenir
- **İzin yönetimi** — şua, nikah, ölüm, hastalık, yıllık
- **Ek mesai ataması** — az / orta yoğunluk
- **Otomatik çizelge üretimi** (tüm kuralları otomatik uygular)
- **Excel export** — renkli, baskıya hazır çizelge
- **Yazdır** — tarayıcıdan doğrudan yazdırma

### Uygulanan Kurallar
| Kural | Açıklama |
|-------|----------|
| Nöbet ertesi | Gece nöbeti (16-8, 8-8) sonrası ertesi gün çalışmaz |
| Ay sonu / başı | Ayın son günü çalışan, 1. gün çalışmaz |
| Mesaici | Hafta içi çalışır, resmi tatillerde izinlidir |
| Eşit dağılım | Ek mesailer kişiler arasında eşit dağıtılır |
| İzin önceliği | İzin günleri nöbet atamasından önce gelir |

---

## Gereksinimler

- **.NET 8 SDK** → https://dotnet.microsoft.com/download
- **SQL Server** (Express yeterli) → https://www.microsoft.com/sql-server
- **Visual Studio 2022** veya VS Code

---

## Kurulum Adımları

### 1. Bağlantı dizesini ayarla

`appsettings.json` dosyasını aç ve kendi sunucun/veritabanın ile güncelle:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=SUNUCU_ADI;Database=NobetCizelgesiDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

> **Not:** SQL Authentication kullanıyorsan:
> `Server=.;Database=NobetCizelgesiDB;User Id=sa;Password=sifren;TrustServerCertificate=True;`

### 2. NuGet paketlerini yükle

```bash
dotnet restore
```

### 3. Veritabanını oluştur

Uygulama ilk çalıştığında migration'ı otomatik uygular ve temel verileri (Türkiye resmi tatilleri, varsayılan ayarlar) ekler.

Alternatif — manuel migration:
```bash
dotnet ef database update
```

### 4. Uygulamayı çalıştır

```bash
dotnet run
```

Tarayıcıda aç: `https://localhost:5001`

---

## İlk Kullanım

1. **Çalışanlar** sayfasına git → Tüm çalışanları ekle
2. **Ayarlar** sayfasına git → Hangi vardiya tiplerinin aktif olduğunu seç
3. Ana sayfadan **"Bu Ay Çizelge Oluştur"** butonuna tıkla
4. **Aylık ayarlar** ekranında:
   - Mesaici olacak kişileri seç
   - Varsa izin kayıtlarını ekle
   - Ek mesai ataması yap (isteğe bağlı)
5. **"Çizelge Oluştur"** butonuna tıkla
6. Çizelgeyi görüntüle, Excel olarak indir veya yazdır

---

## Proje Yapısı

```
NobetCizelgesi/
├── Controllers/          # MVC Controller'lar
│   ├── HomeController.cs
│   ├── EmployeeController.cs
│   ├── ScheduleController.cs  ← Excel export burada
│   └── SettingsController.cs
├── Data/
│   ├── AppDbContext.cs   # EF Core context
│   └── DbSeeder.cs       # Başlangıç verileri
├── Models/               # Veri modelleri
├── Services/
│   └── ScheduleGeneratorService.cs  ← Ana algoritma
├── ViewModels/
├── Views/
│   ├── Employee/
│   ├── Schedule/
│   │   ├── Setup.cshtml  # Aylık ayarlar
│   │   ├── View.cshtml   # Çizelge görünümü
│   │   └── Previous.cshtml
│   ├── Settings/
│   └── Shared/_Layout.cshtml
└── wwwroot/
    ├── css/site.css
    └── js/site.js
```

---

## Sık Sorulan Sorular

**Çizelge yanlış oluştuysa ne yapabilirim?**
Ayarlar ekranından "Sil" butonuyla çizelgeyi silip yeniden oluşturabilirsin.

**Ramazan / Kurban Bayramı tarihlerini nasıl eklerim?**
Ayarlar → Resmi Tatiller bölümünden "Her yıl tekrar et" seçeneğini kapatarak tek seferlik tarih ekleyebilirsin.

**Bir kişi hem mesaici hem nöbetçi olabilir mi?**
Hayır. Mesaici seçilen kişiler hafta içi mesai yapacak şekilde işaretlenir; bunlar nöbet rotasyonuna dahil edilmez.
