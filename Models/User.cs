using System.ComponentModel.DataAnnotations;

namespace REWES_WEB_SİTESİ.Models
{
    public class User 
    {
        [Key] // Bu alanın birincil anahtar (ID) olduğunu belirtir
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Role { get; set; } = "Member";
        public string? PasswordResetCode { get; set; } // 6 haneli kod için
public DateTime? ResetCodeExpiration { get; set; } // Kodun geçerlilik süresi (örneğin 10 dk)
    }
}