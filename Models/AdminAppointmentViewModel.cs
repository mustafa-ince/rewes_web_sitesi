namespace REWES_WEB_SİTESİ.Models
{
    public class AdminAppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string UserFullName { get; set; }
        public string UserEmail { get; set; }
        public DateTime SlotStartTime { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
    }
}