using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicAppointment.Models;
using Microsoft.EntityFrameworkCore;
namespace ClinicAppointment.DTO
{
    public class ClinicTimingDTO
    {
        [Key]
        public int TimingID { get; set; }
        public int ClinicID { get; set; }
        public string? ClinicName { get; set; }
        public int DayID { get; set; }
        public string? DayName { get; set; }
        public string OpeningTime { get; set; }

        public string ClosingTime { get; set; }
    }
}



