using ClinicAppointment.Models;
using ClinicAppointment.Data;
using ClinicAppointment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAppointment.BusinessLayer;
using ClinicAppointment.DTO;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        public ClinicAppointmentController(ApplicationDBContext context,
                                           ClinicTimingBAL clinicTimingBal,
                                           ICrudService<BookAppointmentEntity> clinicAppointment,
                                           ILogger<ClinicAppointmentController> logger)
        {
            _context = context;
            _clinicAppointment = clinicAppointment;

            _logger = logger;

            _clinicTimingBal = clinicTimingBal;
        }

        [HttpGet("/api/ClinicAppointment/GetClinicData")]

        public async Task<IActionResult> GetClinicData()
        {
            var clinic = await _clinicTimingBal.GetClinicData();

            if (!clinic.Any())
            {
                return NotFound("No clinic found");
            }
            return Ok(clinic);
        }

        
        [HttpGet("GetClinicTimeSlots")]
        public async Task<IActionResult> GetClinicTimeSlots(int clinicId, DateTime appointmentDate)
        {
            if (clinicId <= 0)
            {
                return BadRequest("Invalid clinic ID.");
            }

            if (appointmentDate == default)
            {
                return BadRequest("Invalid appointment date.");
            }

            var slots = await _clinicTimingBal.GetAvailableTimeSlotsAsync(clinicId, appointmentDate);

            if (slots.Count==0)
            {
                return NotFound("No slots found for this clinic and day.");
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

            var result = new BookAppointmentEntity
            {
                PatientName = bookAppointment.PatientName,
                ClinicID = bookAppointment.ClinicID,
                AppointmentDate = bookAppointment.AppointmentDate,
                AvailableSlot = bookAppointment.AvailableSlot,

            };

            await _clinicAppointment.CreateAsync(bookAppointment);

            return Ok(new { status = true, message = "Your Slot Booked successfully" });
        }

        [HttpGet("GetClinicAppointment")]
        public async Task<IActionResult> GetClinicAppointment()
        {
            var result = await (from book in _context.BookAppointmentEntity
                                join clinic in _context.ClinicRegistrationEntity
                                on book.ClinicID equals clinic.ClinicID
                                select new BookAppointmentDTO
                                {
                                    AppointmentId = book.AppointmentId,
                                    PatientName = book.PatientName,
                                    ClinicName = clinic.ClinicName,
                                    AppointmentDate = book.AppointmentDate,

                                    AvailableSlot = book.AvailableSlot
                                }).ToListAsync();


            return Ok(result);
        }

        [HttpGet("GetAppointmentByDate")]
        public async Task<IActionResult> GetAppointmentByDate(DateTime date)
        {
            //if (!DateTime.TryParse(date, out DateTime appointmentDate))
            //{
            //    return BadRequest("Invalid date format.");
            //}

            var appointment = await _clinicTimingBal.GetAppointmentByDate(date);

            if (!appointment.Any())
            {
                return NotFound();
            }

            return Ok(appointment);

        }
    }
}
