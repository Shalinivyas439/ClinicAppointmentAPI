using ClinicAppointment.Models;
using ClinicAppointment.Data;
using ClinicAppointment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAppointment.BusinessLayer;
using ClinicAppointment.DTO;
using System.Globalization;


namespace ClinicAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicAppointmentController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ICrudService<BookAppointmentEntity> _clinicAppointment;

        private readonly ILogger<ClinicAppointmentController> _logger;

        private readonly ClinicTimingBAL _clinicTimingBal;

        public ClinicAppointmentController(ApplicationDBContext context, ClinicTimingBAL clinicTimingBal, ICrudService<BookAppointmentEntity> clinicAppointment, ILogger<ClinicAppointmentController> logger)
        {
            _context = context;
            _clinicAppointment = clinicAppointment;

            _logger = logger;

            _clinicTimingBal = clinicTimingBal;
        }
        [HttpGet("GetClinicData")]
        public async Task<IActionResult> GetClinicData()
        {
            var clinic = await _clinicTimingBal.GetClinicData();

            if (clinic == null || !clinic.Any())
            {
                return NotFound("No clinic found");
            }
            return Ok(clinic);
        }

        [HttpGet("GetClinicTimeSlots")]
        public async Task<IActionResult> GetClinicTimeSlots(int clinicId, string date)
        {
            if (!DateTime.TryParse(date, out DateTime appointmentDate))
            {
                return BadRequest("Invalid date format.");
            }

            var dayOfWeek = (int)appointmentDate.DayOfWeek;
            int mappedDayId = dayOfWeek == 0 ? 7 : dayOfWeek;

            var timing = await _context.ClinicTimingEntity
                .Where(t => t.ClinicID == clinicId && t.DayID == mappedDayId)
                .FirstOrDefaultAsync();

            if (timing == null)
            {
                return NotFound("No timing found for this clinic and day.");
            }

            var bookedSlots = await _context.BookAppointmentEntity
                .Where(b => b.ClinicID == clinicId && b.AppointmentDate.Date == appointmentDate.Date)
                .Select(b => b.AvailableSlot)
                .ToListAsync();

            var slots = new List<string>();
            var start = timing.OpeningTime;
            var end = timing.ClosingTime;

            while (start.AddMinutes(30) <= end)
            {
                var slot = $"{start:hh\\:mm tt} - {start.AddMinutes(30):hh\\:mm tt}";

                if (!bookedSlots.Contains(slot))
                {
                    slots.Add(slot);
                }

                start = start.AddMinutes(30);
            }

            return Ok(slots);
        }


        [HttpPost("InsertClinicAppointment")]
        public async Task<IActionResult> InsertClinicAppointment(BookAppointmentEntity bookAppointment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //var opening = DateTime.ParseExact(clinicTiming.OpeningTime, "h:mm tt", CultureInfo.InvariantCulture);
            //var closing = DateTime.ParseExact(clinicTiming.ClosingTime, "h:mm tt", CultureInfo.InvariantCulture);
            var result = new BookAppointmentEntity
            {
                PatientName = bookAppointment.PatientName,
                ClinicID = bookAppointment.ClinicID,
                //ClinicName= bookAppointment.ClinicName,
                AppointmentDate = bookAppointment.AppointmentDate,
                AvailableSlot = bookAppointment.AvailableSlot,
                
            };

            await _clinicAppointment.CreateAsync(bookAppointment);

            return Ok(new { status = true, message = "Clinic Timing Inserted successfully" });
        }

        [HttpGet("GetClinicAppointment")]
        public async Task<IActionResult> GetClinicAppointment()
        {
            var result = await (from book in _context.BookAppointmentEntity
                                join clinic in _context.ClinicRegistrationEntity
                                on book.ClinicID equals clinic.ClinicID
                                select new
                                {
                                    book.AppointmentId,
                                    book.PatientName,
                                    book.ClinicID,
                                    clinic.ClinicName,
                                    AppointmentDate = book.AppointmentDate.ToString("dd/MM/yyyy"),
                                    book.AvailableSlot
                                }).ToListAsync();

            if (result == null || !result.Any())
            {
                return NotFound("No Clinic Timing found");
            }

            return Ok(result);
        }

    }
}
