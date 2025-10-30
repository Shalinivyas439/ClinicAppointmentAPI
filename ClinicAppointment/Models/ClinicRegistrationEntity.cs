using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Models
{
    public class ClinicRegistrationEntity
    {
        [Key]
        public int ClinicID { get; set; }
        [Unicode(false)]
        [StringLength(100)]
        public required string ClinicName { get; set; }
        [Unicode(false)]
        [StringLength(100)]
        public required string ParmanentAddress { get; set; }

        [Unicode(false)]
        [StringLength(11)]
        public required string ClinicContactNumber { get; set; }
        [StringLength(100)]
        public required string ClinicEmail { get; set; }

        public required int Slottime { get; set; }
        public bool IsActive { get; set; }
    }
}

