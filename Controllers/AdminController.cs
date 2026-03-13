using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using REWES_WEB_SİTESİ.Data;
using REWES_WEB_SİTESİ.Models;

namespace REWES_WEB_SİTESİ.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Oturumdaki rolü kontrol eder
        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";

        // SEANS YÖNETİMİ: Saatleri listeleme
        public IActionResult ManageSlots()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var slots = _context.TimeSlots.OrderBy(s => s.StartTime).ToList();
            return View(slots);
        }

        // Yeni seans ekleme
        [HttpPost]
        public IActionResult AddSlot(DateTime startTime)
        {
            if (!IsAdmin()) return Unauthorized();
            var newSlot = new TimeSlot { StartTime = startTime, IsAvailable = true };
            _context.TimeSlots.Add(newSlot);
            _context.SaveChanges();
            return RedirectToAction("ManageSlots");
        }

        // Mevcut seansı güncelleme
        // AdminController.cs içindeki UpdateSlot metodunu şu şekilde güncelleyin:
[HttpPost]
public IActionResult UpdateSlot(int id, DateTime startTime, bool isAvailable)
{
    if (!IsAdmin()) return Unauthorized();
    
    var slot = _context.TimeSlots.Find(id);
    if (slot != null)
    {
        slot.StartTime = startTime;
        slot.IsAvailable = isAvailable; // Dışarıdan randevu alındığında admin bunu false yaparak webden alımı kapatır.
        _context.SaveChanges();
        TempData["SuccessMessage"] = "Seans durumu başarıyla güncellendi.";
    }
    return RedirectToAction("ManageSlots");
}

        // RANDEVU YÖNETİMİ: Gelen talepleri Join ile birleştirerek listeleme
        public IActionResult ManageAppointments()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var query = from app in _context.Appointments
                        join user in _context.Users on app.UserId equals user.Id
                        join slot in _context.TimeSlots on app.TimeSlotId equals slot.Id
                        select new AdminAppointmentViewModel
                        {
                            AppointmentId = app.Id,
                            UserFullName = user.FullName,
                            UserEmail = user.Email,
                            SlotStartTime = slot.StartTime,
                            RequestDate = app.AppointmentDate,
                            Status = app.Status
                        };

            return View(query.OrderByDescending(x => x.RequestDate).ToList());
        }
[HttpPost]
public IActionResult UpdateStatus(int id, string status)
{
    if (!IsAdmin()) return Unauthorized();
    
    var app = _context.Appointments.Find(id);
    if (app != null)
    {
        app.Status = status;
        var slot = _context.TimeSlots.Find(app.TimeSlotId);
        
        if (slot != null)
        {
            // Eğer admin randevuyu iptal ederse, seansı tekrar webden alıma açar
            if (status == "İptal Edildi")
            {
                slot.IsAvailable = true;
            }
            // Beklemedeki randevu onaylanırsa seans kapalı kalmaya devam eder
            else if (status == "Onaylandı")
            {
                slot.IsAvailable = false;
            }
        }
        _context.SaveChanges();
        TempData["SuccessMessage"] = "Randevu durumu güncellendi.";
    }
    return RedirectToAction("ManageAppointments");
}
      
    }
}