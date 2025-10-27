using ClinicAppointment.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace ClinicAppointment.Data
{
    public partial class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext()
        {
        }

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }

        public DbSet<ClinicRegistrationEntity> ClinicRegistrationEntity { get; set; }
        public DbSet<UserRegistrationEntity> UserRegistrationEntity { get; set; }
        public DbSet<LoginEntity> LoginEntity { get; set; }
        public DbSet<ClinicTimingEntity> ClinicTimingEntity { get; set; }
        public DbSet<MstDays> MstDays { get; set; }
        public DbSet<BookAppointmentEntity> BookAppointmentEntity { get; set; }

       
    }

}
