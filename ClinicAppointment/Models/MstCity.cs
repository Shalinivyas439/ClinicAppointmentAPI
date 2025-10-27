using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment.Models
{
    public class MstCity
    {
        [Key]
        public int CityID { get; set; }
        [Unicode(false)]
        [StringLength(50)]
        public required string CityName { get; set; }
        
    }
}
