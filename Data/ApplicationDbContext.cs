using Microsoft.EntityFrameworkCore;
using REWES_WEB_SİTESİ.Models;
namespace REWES_WEB_SİTESİ.Data;
public class ApplicationDbContext : DbContext {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<TimeSlot> TimeSlots { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
}