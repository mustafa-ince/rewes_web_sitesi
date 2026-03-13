namespace REWES_WEB_SİTESİ.Models // 'İ' harfine dikkat
{
    public class Appointment {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TimeSlotId { get; set; }
        public DateTime AppointmentDate { get; set; } 
        public string Status { get; set; } 
    }
}