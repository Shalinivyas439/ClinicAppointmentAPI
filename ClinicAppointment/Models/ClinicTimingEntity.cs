using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace ClinicAppointment.Models
{
    public class ClinicTimingEntity
    {
        [Key]
    public int TimingID { get; set; }
     public int ClinicID { get; set; }
     public int DayID { get; set; }
     public DateTime OpeningTime { get; set; }

     public DateTime ClosingTime { get; set; }
       
    }
}
