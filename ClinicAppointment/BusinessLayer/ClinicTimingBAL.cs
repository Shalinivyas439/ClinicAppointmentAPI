using ClinicAppointment.DTO;
using ClinicAppointment.Models;
using ClinicAppointment.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static ClinicAppointment.BusinessLayer.ClinicTimingBAL;
using System;

namespace ClinicAppointment.BusinessLayer
{
    public class ClinicTimingBAL
    {
        private readonly ApplicationDBContext _DbContext;
        public ClinicTimingBAL(ApplicationDBContext applicationDbContext)
        {
            _DbContext = applicationDbContext;
        }
        public async Task<IEnumerable<ClinicRegistrationDTO>> GetClinicData()
        {
            var res = from t1 in _DbContext.ClinicRegistrationEntity
                      where t1.IsActive == true
                      select new ClinicRegistrationDTO
                      {
                          ClinicID = t1.ClinicID,
                          ClinicName = t1.ClinicName,
                      };
            return await res.ToListAsync();

        }
        public async Task<IEnumerable<MstDays>> GetDaysData()

        {
            var res = from t1 in _DbContext.MstDays

                      select new MstDays
                      {
                          DayID = t1.DayID,
                          DayName = t1.DayName,
                      };
            return await res.ToListAsync();

        }
        public async Task<IEnumerable<UserRegistrationDTO>> GetPatientData()
        {
            var res = from t1 in _DbContext.UserRegistrationEntity

                      select new UserRegistrationDTO
                      {
                          PatientID = t1.PatientID,
                          PatientName = t1.PatientName,
                      };
            return await res.ToListAsync();

        }
        //public async Task<List<string>> GetAvailableTimeSlotsAsync(int clinicId, DateTime appointmentDate)
        //{
        //    var dayOfWeek = (int)appointmentDate.DayOfWeek;
        //    int mappedDayId = dayOfWeek == 0 ? 7 : dayOfWeek;

        //    var timings = await _DbContext.ClinicTimingEntity
        //        .Where(t => t.ClinicID == clinicId && t.DayID == mappedDayId )
        //        .ToListAsync();

        //    if (timings == null || !timings.Any())
        //    {
        //        return new List<string>();
        //    }

        //    var bookedSlots = await _DbContext.BookAppointmentEntity
        //        .Where(b => b.ClinicID == clinicId && b.AppointmentDate.Date == appointmentDate.Date)
        //        .Select(b => b.AvailableSlot)
        //        .ToListAsync();

        //    var slots = new List<string>();

        //    foreach (var timing in timings)
        //    {
        //        var start = timing.OpeningTime;
        //        var end = timing.ClosingTime;

        //        while (start.AddMinutes(30) <= end)
        //        {
        //            var slot = $"{start:hh\\:mm tt} - {start.AddMinutes(30):hh\\:mm tt}";

        //            if (!bookedSlots.Contains(slot))
        //            {
        //                slots.Add(slot);
        //            }

        //            start = start.AddMinutes(30);
        //        }
        //    }

        //    return slots
        //        .OrderBy(s => DateTime.Parse(s.Split('-')[0].Trim()))
        //        .ToList();
        //}
        public async Task<List<string>> GetAvailableTimeSlotsAsync(int clinicId, DateTime appointmentDate)
        {
            // 🔹 Get DayID (Sunday = 7)
            var dayOfWeek = (int)appointmentDate.DayOfWeek;
            int mappedDayId = dayOfWeek == 0 ? 7 : dayOfWeek;

            // 🔹 Get SlotTime (int) from ClinicRegistration table
            var clinic = await _DbContext.ClinicRegistrationEntity
                .Where(c => c.ClinicID == clinicId)
                .Select(c => new { c.Slottime })
                .FirstOrDefaultAsync();

            if (clinic == null)
            {
                return new List<string>(); // clinic not found
            }

            int slotDuration = clinic.Slottime > 0 ? clinic.Slottime : 30; // default 30 min if invalid

            // 🔹 Get timings for that day
            var timings = await _DbContext.ClinicTimingEntity
                .Where(t => t.ClinicID == clinicId && t.DayID == mappedDayId)
                .ToListAsync();

            if (timings == null || !timings.Any())
            {
                return new List<string>();
            }

            // 🔹 Get already booked slots for that date
            var bookedSlots = await _DbContext.BookAppointmentEntity
                .Where(b => b.ClinicID == clinicId && b.AppointmentDate.Date == appointmentDate.Date)
                .Select(b => b.AvailableSlot)
                .ToListAsync();

            var availableSlots = new List<string>();

            // 🔹 Generate available slots based on Slottime
            foreach (var timing in timings)
            {
                var start = timing.OpeningTime;
                var end = timing.ClosingTime;

                while (start.AddMinutes(slotDuration) <= end)
                {
                    var slot = $"{start:hh\\:mm tt} - {start.AddMinutes(slotDuration):hh\\:mm tt}";

                    if (!bookedSlots.Contains(slot))
                    {
                        availableSlots.Add(slot);
                    }

                    start = start.AddMinutes(slotDuration);
                }
            }

            // 🔹 Sort slots chronologically before returning
            return availableSlots
                .OrderBy(s => DateTime.Parse(s.Split('-')[0].Trim()))
                .ToList();
        }


        public async Task<IEnumerable<BookAppointmentDTO>> GetAppointmentByDate(DateTime date)
        {
            
            var appointments = await (from book in _DbContext.BookAppointmentEntity
                                      join clinic in _DbContext.ClinicRegistrationEntity on book.ClinicID equals clinic.ClinicID
                                      where book.AppointmentDate.Date == date.Date 
                                      select new BookAppointmentDTO
                                      {
                                          AppointmentId = book.AppointmentId,
                                          PatientName = book.PatientName,
                                          ClinicName = clinic.ClinicName,
                                          AppointmentDate = book.AppointmentDate,
                                          AvailableSlot = book.AvailableSlot
                                      }).ToListAsync();

            return appointments;
        }

    }
}

