using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using REWES_WEB_SİTESİ.Data;
using REWES_WEB_SİTESİ.Models;

namespace REWES_WEB_SİTESİ.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Ana Sayfa: Tanıtım ve özet boş saatleri listeler
    public IActionResult Index()
    {
        var availableSlots = _context.TimeSlots
            .Where(s => s.IsAvailable)
            .OrderBy(s => s.StartTime)
            .ToList();
            
        return View(availableSlots);
    }

    // Ayrı sayfa olarak tüm boş saatleri listeler
    public IActionResult AvailableSlots()
    {
        var slots = _context.TimeSlots
            .Where(s => s.IsAvailable)
            .OrderBy(s => s.StartTime)
            .ToList();

        return View(slots);
    }

    // Kullanıcının kendi aldığı randevuları listeler
    public IActionResult MyAppointments()
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        var userName = HttpContext.Session.GetString("UserName"); // Oturumdaki ismi al

        if (string.IsNullOrEmpty(userIdString)) 
            return RedirectToAction("Login", "Account");

        int userId = int.Parse(userIdString);

        // HATA DÜZELTMESİ: Nesne ilişkisi olmadığı için manuel JOIN kullanıldı
        var myApps = (from app in _context.Appointments
                      join slot in _context.TimeSlots on app.TimeSlotId equals slot.Id
                      where app.UserId == userId
                      select new AdminAppointmentViewModel 
                      {
                          AppointmentId = app.Id,
                          SlotStartTime = slot.StartTime,
                          Status = app.Status,
                          RequestDate = app.AppointmentDate,
                          UserFullName = userName ?? "Değerli Üyemiz",
                          UserEmail = "" // Kullanıcı sayfasında mail gerekmediği için boş geçilebilir
                      }).OrderByDescending(x => x.SlotStartTime).ToList();

        return View(myApps);
    }

    [HttpPost]
    public IActionResult BookAppointment(int slotId)
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        
        // 1. ADIM: Giriş kontrolü ve akıllı yönlendirme
        if (string.IsNullOrEmpty(userIdString)) 
        {
            TempData["LoginMessage"] = "Randevu alabilmek için lütfen önce giriş yapın veya kayıt olun.";
            return RedirectToAction("Login", "Account");
        }

        // 2. ADIM: Randevu oluşturma mantığı
        var slot = _context.TimeSlots.Find(slotId);
        
        if (slot != null && slot.IsAvailable)
        {
            // Seansı rezerve et
            slot.IsAvailable = false;

            var appointment = new Appointment
            {
                UserId = int.Parse(userIdString),
                TimeSlotId = slotId,
                AppointmentDate = DateTime.Now,
                Status = "Beklemede" // Admin onayı için varsayılan durum "Beklemede" olmalı
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            
            TempData["SuccessMessage"] = "Randevu talebiniz alındı! Admin onayından sonra Randevularım sayfasında 'Onaylandı' olarak görünecektir.";
            return RedirectToAction("MyAppointments");
        }

        return RedirectToAction("AvailableSlots");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}