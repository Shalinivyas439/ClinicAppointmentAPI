using ClinicAppointment.DTO;
using ClinicAppointment.Models;
using ClinicAppointment.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointment.BusinessLayer
{
    public class ClinicTimingBAL
    {
        private readonly ApplicationDBContext _DbContext;
        public ClinicTimingBAL(ApplicationDBContext applicationDbContext)
        {
            _DbContext = applicationDbContext;
        }
        public async Task<IEnumerable<object>> GetClinicData()
        {
            var res = from t1 in _DbContext.ClinicRegistrationEntity
                      where  t1.IsActive == true
                      select new
                      {
                          t1.ClinicID,
                          t1.ClinicName,
                      };
            return await res.ToListAsync();

        }
        public async Task<IEnumerable<object>> GetDaysData()
        {
            var res = from t1 in _DbContext.MstDays
                      
                      select new
                      {
                          t1.DayID,
                          t1.DayName,
                      };
            return await res.ToListAsync();

        }
        public async Task<IEnumerable<object>> GetPaitentData()
        {
            var res = from t1 in _DbContext.UserRegistrationEntity

                      select new
                      {
                          t1.PatientID,
                          t1.PatientName,
                      };
            return await res.ToListAsync();

        }
    }
}
