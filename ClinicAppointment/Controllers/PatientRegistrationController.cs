using ClinicAppointment.Models;
using ClinicAppointment.Data;
using ClinicAppointment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ClinicAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientRegistrationController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ICrudService<UserRegistrationEntity> _userRegistration;
        private readonly ICrudService<LoginEntity> _loginEntity;
        private readonly ILogger<PatientRegistrationController> _logger;

        // private readonly MstProductBL _mstProductBL;

        public PatientRegistrationController(ApplicationDBContext context, ICrudService<UserRegistrationEntity> userRegistration, ICrudService<LoginEntity> loginEntity, ILogger<PatientRegistrationController> logger)
        {
            _context = context;
            _userRegistration = userRegistration;
            _loginEntity = loginEntity;
            _logger = logger;

            // _mstProductBL = mstProductBL;
        }

        [HttpGet("GetAllPatientData")]
        public async Task<IActionResult> GetAllPatientData()
        {
            var result = await (from user in _context.UserRegistrationEntity
                                join login in _context.LoginEntity
                                on user.PatientID equals login.patientID
                                select new
                                {
                                    user.PatientID,
                                    user.PatientName,
                                    user.ContactNumber,
                                    user.Age,
                                    user.EmailID,
                                    login.Username,
                                    login.Password
                                }).ToListAsync();

            if (result == null || !result.Any())
            {
                return NotFound("No Patient found");
            }

            return Ok(result);
        }

        [HttpPost("InsertPatientData")]
        public async Task<IActionResult> InsertPatientData(UserRegistrationEntity userRegistration)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                bool isDuplicate = _context.UserRegistrationEntity
                .Any(e => e.PatientName == userRegistration.PatientName);

                if (isDuplicate)
                {
                    return Conflict("Patient Already Registered.");
                }
                await _userRegistration.CreateAsync(userRegistration);
                // Step 2: Generate login ID and password
                string clinicPrefix = userRegistration.PatientName.Length >= 5
    ? userRegistration.PatientName.Substring(0, 5).ToLower()
    : userRegistration.PatientName.ToLower();

                string contactSuffix = userRegistration.ContactNumber.Length >= 4
                    ? userRegistration.ContactNumber.Substring(userRegistration.ContactNumber.Length - 4)
                    : userRegistration.ContactNumber;

                string loginId = $"{clinicPrefix}_{contactSuffix}";
                string password = GenerateFormattedPassword(10);


                // Random 8-char password

                // Step 3: Save login credentials
                var loginEntity = new LoginEntity
                {
                    Username = loginId,
                    Password = password,
                    patientID = userRegistration.PatientID // Assuming Id is set after CreateAsync
                };

                await _loginEntity.CreateAsync(loginEntity);
                // await SendLoginCredentialsEmailAsync(clinicRegistration.ClinicEmail, clinicRegistration.ClinicName, loginId, password);
                return Ok(new
                {
                    status = true,
                    message = "Patient Registered successfully",
                    loginId,
                    password,

                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error In Registered Patient");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error In Registered Clinic");
            }

        }
        public static string GenerateFormattedPassword(int length = 10)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@#$";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        [HttpGet("GetPatientCount")]
        public async Task<IActionResult> GetPatientCount()
        {

            var count = await _context.UserRegistrationEntity.CountAsync();

            return Ok(count);
        }
        //public async Task SendLoginCredentialsEmailAsync(string toEmail, string clinicName, string loginId, string password)
        //    {
        //        var fromAddress = new MailAddress("vyasshalini2020@gmail.com", "Clinic Registration Portal");

        //        var toAddress = new MailAddress(toEmail, clinicName);
        //        const string fromPassword = "Peehu@12345"; // Use secure config or secrets
        //        const string subject = "Clinic Login Credentials";

        //        string body = $@"
        //    Dear {clinicName},

        //    Your clinic has been successfully registered.

        //    Here are your login credentials:
        //    Username: {loginId}
        //    Password: {password}

        //    Please keep this information secure.

        //    Regards,
        //    Your App Team
        //";

        //        var smtp = new SmtpClient
        //        {
        //            Host = "smtp.gmail.com",
        //            Port = 587,
        //            EnableSsl = true,
        //            DeliveryMethod = SmtpDeliveryMethod.Network,
        //            UseDefaultCredentials = false,
        //            Credentials = new NetworkCredential(fromAddress.Address, "your-app-password") // See below
        //        };


        //        using (var message = new MailMessage(fromAddress, toAddress)
        //        {
        //            Subject = subject,
        //            Body = body
        //        })
        //        {
        //            await smtp.SendMailAsync(message);
        //        }
        //    }

    }
}





