using Microsoft.AspNetCore.Mvc;
using REWES_WEB_SİTESİ.Data;
using REWES_WEB_SİTESİ.Models;
using System.Linq;

namespace REWES_WEB_SİTESİ.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kayıt Ol Sayfası (Görüntüleme)
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Kayıt Ol İşlemi (Veritabanına Kayıt)
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                // Varsayılan olarak her yeni kayıt "Member" (Üye) olsun
                user.Role = "Member"; 
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // Giriş Yap Sayfası
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
public IActionResult Login(string email, string password)
{
    // Veritabanında e-posta ve şifre eşleşiyor mu kontrol et
    var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

    if (user != null)
    {
        // Giriş başarılı: Kullanıcı bilgilerini oturuma kaydet
        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserRole", user.Role);
        HttpContext.Session.SetString("Role", user.Role);

        return RedirectToAction("Index", "Home");
    }

    // Giriş başarısız
    ViewBag.Error = "E-posta veya şifre hatalı!";
    return View();
}
public IActionResult Logout()
{
    HttpContext.Session.Clear(); // Tüm oturum bilgilerini sil
    return RedirectToAction("Login");
}
[HttpGet]
public IActionResult ResetPassword(string email) => View(new { Email = email });

[HttpPost]
public IActionResult ResetPassword(string email, string code, string newPassword)
{
    var user = _context.Users.FirstOrDefault(u => u.Email == email && u.PasswordResetCode == code);

    // Kodun süresi dolmuş mu kontrolü
    if (user != null && user.ResetCodeExpiration > DateTime.Now)
    {
        user.Password = newPassword; // Şifreyi güncelle
        user.PasswordResetCode = null; // Kodu temizle
        _context.SaveChanges();
        return RedirectToAction("Login");
    }

    ViewBag.Error = "Geçersiz veya süresi dolmuş kod!";
    return View();
}
[HttpGet]
public IActionResult ForgotPassword() => View();

[HttpPost]
public async Task<IActionResult> ForgotPassword(string email, [FromServices] REWES_WEB_SİTESİ.Services.EmailService emailService)
{
    var user = _context.Users.FirstOrDefault(u => u.Email == email);
    if (user != null)
    {
        // 6 haneli rastgele kod üret
        var code = new Random().Next(100000, 999999).ToString();
        user.PasswordResetCode = code;
        user.ResetCodeExpiration = DateTime.Now.AddMinutes(10); // 10 dakika geçerli
        _context.SaveChanges();

        // Mail gönder
        await emailService.SendEmailAsync(email, "Şifre Sıfırlama Kodu", $"Sıfırlama kodunuz: {code}");
        
        // Kod girme ekranına (ResetPassword) yönlendir
        return RedirectToAction("ResetPassword", new { email = email });
    }
    ViewBag.Error = "Bu e-posta adresi sistemde kayıtlı değil!";
    return View();
}
    }
}