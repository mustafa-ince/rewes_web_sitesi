using System.Net;
using System.Net.Mail;

namespace REWES_WEB_SİTESİ.Services
{
    public class EmailService
    {
        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var client = new SmtpClient("smtp.gmail.com", 587) // Gmail örneği
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("muatafaince38@gmail.com", "yslo jzev wyss djcp")
            };

            await client.SendMailAsync(new MailMessage("muatafaince38@gmail.com", toEmail, subject, message));
        }
    }
}