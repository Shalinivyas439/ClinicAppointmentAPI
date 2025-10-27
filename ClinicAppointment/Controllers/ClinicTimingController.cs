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
    public class ClinicTimingController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ICrudService<ClinicTimingEntity> _clinicTiming;
        
        private readonly ILogger<ClinicTimingController> _logger;

        private readonly ClinicTimingBAL _clinicTimingBal;

        public ClinicTimingController(ApplicationDBContext context,ClinicTimingBAL clinicTimingBal, ICrudService<ClinicTimingEntity> clinicTiming, ILogger<ClinicTimingController> logger)
        {
            _context = context;
            _clinicTiming = clinicTiming;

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

        [HttpGet("GetDaysData")]
        public async Task<IActionResult> GetDaysData()
        {
            var day = await _clinicTimingBal.GetDaysData();

            if (day == null || !day.Any())
            {
                return NotFound("No Days found");
            }
            return Ok(day);
        }
        [HttpGet("GetPatientData")]
        public async Task<IActionResult> GetPatientData()
        {
            var paitent = await _clinicTimingBal.GetPaitentData();

            if (paitent == null || !paitent.Any())
            {
                return NotFound("No clinic found");
            }
            return Ok(paitent);
        }
        [HttpPost("InsertClinicTiming")]
        public async Task<IActionResult> InsertClinicTiming([FromBody] ClinicTimingDTO clinicTiming)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var opening = DateTime.ParseExact(clinicTiming.OpeningTime, "h:mm tt", CultureInfo.InvariantCulture);
            var closing = DateTime.ParseExact(clinicTiming.ClosingTime, "h:mm tt", CultureInfo.InvariantCulture);
            var timing = new ClinicTimingEntity
            {
                ClinicID = clinicTiming.ClinicID,
                //ClinicName= clinicTiming.ClinicName,
                DayID = clinicTiming.DayID,
                OpeningTime = opening,
                ClosingTime = closing,
            };

            await _clinicTiming.CreateAsync(timing);

                return Ok(new { status = true, message = "Clinic Timing Inserted successfully" });
            }
        [HttpGet("GetAllClinicTiming")]
        public async Task<IActionResult> GetAllClinicTiming()
        {
            var result = await (from user in _context.ClinicTimingEntity
                                join clinic in _context.ClinicRegistrationEntity
                                on user.ClinicID equals clinic.ClinicID
                                join day in _context.MstDays
                                on user.DayID equals day.DayID
                                select new
                                {
                                    user.TimingID,
                                    user.ClinicID,
                                    clinic.ClinicName,
                                    user.DayID,
                                    day.DayName,
                                    OpeningTime = user.OpeningTime.ToString("hh:mm tt"),
                                    ClosingTime = user.ClosingTime.ToString("hh:mm tt")
                                }).ToListAsync();

            if (result == null || !result.Any())
            {
                return NotFound("No Clinic Timing found");
            }

            return Ok(result);
        }
    }
    }


