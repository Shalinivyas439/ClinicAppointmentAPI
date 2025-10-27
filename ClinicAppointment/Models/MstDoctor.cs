using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Models
{
    public class MstDoctor
    {
        [Key]
        public int DoctorID { get; set; }
        [Unicode(false)]
        [StringLength(50)]
        public required string DoctorName { get; set; }
        
    }
}
