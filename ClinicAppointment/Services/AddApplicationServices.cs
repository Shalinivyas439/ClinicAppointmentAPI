using ClinicAppointment.BusinessLayer;
using ClinicAppointment.Models;

namespace ClinicAppointment.Services
{
    public static class RegistredServices
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            
            services.AddScoped<ICrudService<ClinicRegistrationEntity>, CrudService<ClinicRegistrationEntity>>();
            services.AddScoped<ICrudService<UserRegistrationEntity>, CrudService<UserRegistrationEntity>>();
            services.AddScoped<ICrudService<LoginEntity>, CrudService<LoginEntity>>();
            services.AddScoped<ICrudService<ClinicTimingEntity>, CrudService<ClinicTimingEntity>>();
            services.AddScoped<ICrudService<BookAppointmentEntity>, CrudService<BookAppointmentEntity>>();

            services.AddScoped<ICrudService<ClinicTimingBAL>, CrudService<ClinicTimingBAL>>();
            
        }
    }
}
