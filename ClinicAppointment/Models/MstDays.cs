using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Models
{
    public class MstDays
    {
        [Key]
        public int DayID { get; set; }
        [Unicode(false)]
        [StringLength(10)]
        public required string DayName { get; set; }

    }
}


