using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicAppointment.Models;
using Microsoft.EntityFrameworkCore;
namespace ClinicAppointment.DTO
{
    public class BookAppointmentDTO
    {
        [Key]
        public int AppointmentId { get; set; }
        public int ClinicID { get; set; }
        public string? ClinicName { get; set; }
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AvailableSlot { get; set; }

    }
}
