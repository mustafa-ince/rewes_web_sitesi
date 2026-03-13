namespace REWES_WEB_SİTESİ.Models
{
    public class TimeSlot {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}