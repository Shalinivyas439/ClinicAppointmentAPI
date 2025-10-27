using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Models
{
    public class LoginEntity
    {
        [Key]
        public int LoginId { get; set; }

        public int? ClinicID { get; set; }
        public int? patientID { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}
