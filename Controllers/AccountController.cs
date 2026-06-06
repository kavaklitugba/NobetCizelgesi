using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NobetCizelgesi.Data;
using NobetCizelgesi.Models;
using System.Security.Claims;

namespace NobetCizelgesi.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Kullanıcı adı ve şifre zorunludur.";
            return View();
        }

        var user = await _db.AppUsers
            .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

        if (user == null)
        {
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        var hasher = new PasswordHasher<AppUser>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        // Claim oluştur
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new("HospitalName", user.HospitalName),
            new("IsAdmin", user.IsAdmin.ToString().ToLower())
        };

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/Register  (sadece admin görebilir)
    [HttpGet]
    public IActionResult Register()
    {
        // Sadece mevcut admin kullanıcı veya henüz hiç kullanıcı yoksa
        bool hasUsers = _db.AppUsers.Any();
        bool isAdmin  = User.FindFirstValue("IsAdmin") == "true";

        if (hasUsers && !isAdmin)
            return RedirectToAction("Login");

        return View();
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string username, string password,
        string confirmPassword, string hospitalName, string? email)
    {
        if (password != confirmPassword)
        {
            ViewBag.Error = "Şifreler eşleşmiyor.";
            return View();
        }

        if (await _db.AppUsers.AnyAsync(u => u.Username == username))
        {
            ViewBag.Error = "Bu kullanıcı adı zaten kullanılıyor.";
            return View();
        }

        var hasher = new PasswordHasher<AppUser>();
        var newUser = new AppUser
        {
            Username     = username,
            HospitalName = hospitalName,
            Email        = email,
            IsAdmin      = false,
            IsActive     = true,
            CreatedAt    = DateTime.Now
        };
        newUser.PasswordHash = hasher.HashPassword(newUser, password);

        _db.AppUsers.Add(newUser);
        await _db.SaveChangesAsync();

        // Yeni kullanıcı için varsayılan ayarlar ve tatiller
        _db.GeneralSettings.Add(new GeneralSettings
        {
            UserId           = newUser.Id,
            EnableShift_8_16 = true,
            EnableShift_16_8 = true,
            EnableShift_8_24 = false,
            EnableShift_8_8  = false,
            MinWorkingHours  = 0,
            NobetPerDay      = 1
        });
        DbSeeder.SeedHolidays(_db, newUser.Id);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{username}' kullanıcısı oluşturuldu. Giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/ChangePassword
    [HttpGet]
    public IActionResult ChangePassword()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction(nameof(Login));
        return View();
    }

    // POST: /Account/ChangePassword
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction(nameof(Login));

        if (newPassword != confirmPassword)
        {
            ViewBag.Error = "Yeni şifreler eşleşmiyor.";
            return View();
        }

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user   = await _db.AppUsers.FindAsync(userId);
        if (user == null) return RedirectToAction(nameof(Login));

        var hasher = new PasswordHasher<AppUser>();
        var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);
        if (verify == PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Mevcut şifre hatalı.";
            return View();
        }

        user.PasswordHash = hasher.HashPassword(user, newPassword);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Şifre başarıyla değiştirildi.";
        return RedirectToAction("Index", "Home");
    }
}
