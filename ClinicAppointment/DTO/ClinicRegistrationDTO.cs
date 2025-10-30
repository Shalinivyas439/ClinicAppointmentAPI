using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicAppointment.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.DTO
{
    public class ClinicRegistrationDTO
    {
        [Key]
        public int ClinicID { get; set; }
        [Unicode(false)]
        [StringLength(100)]
        public required string ClinicName { get; set; }
        [Unicode(false)]
        [StringLength(100)]
        public string ParmanentAddress { get; set; }

        [Unicode(false)]
        [StringLength(11)]
        public string ClinicContactNumber { get; set; }
        [StringLength(100)]
        public string ClinicEmail { get; set; }
    }
}
