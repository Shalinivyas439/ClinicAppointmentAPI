using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.Models
{
    public class UserRegistrationEntity
    {
        [Key]
        public int PatientID { get; set; }

        [Unicode(false)]
        public required string PatientName { get; set; }

       
        [Unicode(false)]
        public required string ContactNumber { get; set; }

        [Required]
        public Int16 Age { get; set; }

        [Unicode(false)]
        public string? EmailID { get; set; }
        //public int CityID { get; set; }
        public bool IsActive { get; set; }
    }
}

