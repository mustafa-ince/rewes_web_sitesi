using Microsoft.EntityFrameworkCore;
using REWES_WEB_SİTESİ.Data;
using REWES_WEB_SİTESİ.Services; // 1. Bu satırı ekleyerek servis klasörünü projeye tanıtıyoruz

var builder = WebApplication.CreateBuilder(args);

// Veritabanı servisini kayıt ediyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- KRİTİK GÜNCELLEME: EmailService Kaydı ---
// Bu satır olmazsa "Şifremi Unuttum" kısmında mail gönderirken hata alırsın.
builder.Services.AddScoped<EmailService>(); 
// ----------------------------------------------

builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // Session servisini ekle
builder.Services.AddHttpContextAccessor(); // Session'a her yerden erişmek için

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Session middleware'i UseAuthorization'dan önce eklenmelidir
app.UseSession(); 
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();