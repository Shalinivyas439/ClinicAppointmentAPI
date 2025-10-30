using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicAppointment.Models;
using Microsoft.EntityFrameworkCore;
namespace ClinicAppointment.DTO
{
    public class UserRegistrationDTO
    {
        [Key]
        public int PatientID { get; set; }

        [Unicode(false)]
        public required string PatientName { get; set; }


        [Unicode(false)]
        public string? ContactNumber { get; set; }

        [Required]
        public Int16 Age { get; set; }

        [Unicode(false)]
        public string? EmailID { get; set; }
    }
}
