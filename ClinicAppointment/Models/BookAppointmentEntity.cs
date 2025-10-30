using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Models
{
    public class BookAppointmentEntity
    {
        [Key]
        public int AppointmentId { get; set; }
        public int ClinicID { get; set; }
        public string PatientName { get; set; }
        
        public DateTime AppointmentDate { get; set; }

        public string AvailableSlot { get; set; }
        public bool IsActive { get; set; }

    }
}
