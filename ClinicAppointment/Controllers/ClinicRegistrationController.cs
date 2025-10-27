using ClinicAppointment.Models;
using ClinicAppointment.Data;
using ClinicAppointment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ClinicAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicRegistrationController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ICrudService<ClinicRegistrationEntity> _clinicRegistration;
        private readonly ICrudService<LoginEntity> _loginEntity;
        private readonly ILogger<ClinicRegistrationController> _logger;

        // private readonly MstProductBL _mstProductBL;

        public ClinicRegistrationController(ApplicationDBContext context, ICrudService<ClinicRegistrationEntity> clinicRegistration, ICrudService<LoginEntity> loginEntity, ILogger<ClinicRegistrationController> logger)
        {
            _context = context;
            _clinicRegistration = clinicRegistration;
            _loginEntity = loginEntity;
            _logger = logger;

            // _mstProductBL = mstProductBL;
        }

        [HttpGet("GetAllClinicData")]
        public async Task<IActionResult> GetAllClinicData()
        {
            var result = await (from t1 in _context.ClinicRegistrationEntity
                                join login in _context.LoginEntity
                                on t1.ClinicID equals login.ClinicID
                                group new { t1, login } by new
                                {
                                    t1.ClinicID,
                                    t1.ClinicName,
                                    t1.ParmanentAddress,
                                    t1.ClinicContactNumber,
                                    t1.ClinicEmail
                                } into g
                                select new
                                {
                                    g.Key.ClinicID,
                                    g.Key.ClinicName,
                                    g.Key.ParmanentAddress,
                                    g.Key.ClinicContactNumber,
                                    g.Key.ClinicEmail,
                                    Username = g.Select(x => x.login.Username).FirstOrDefault(),
                                    Password = g.Select(x => x.login.Password).FirstOrDefault()
                                }).ToListAsync();

            if (result == null || !result.Any())
            {
                return NotFound("No clinics found");
            }

            return Ok(result);
        }

        [HttpPost("InsertClinicData")]
        public async Task<IActionResult> InsertClinicData(ClinicRegistrationEntity clinicRegistration)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                bool isDuplicate = _context.ClinicRegistrationEntity
                .Any(e => e.ClinicName == clinicRegistration.ClinicName);

                if (isDuplicate)
                {
                    return Conflict("Clinic Already Registered.");
                }
                await _clinicRegistration.CreateAsync(clinicRegistration);
                // Step 2: Generate login ID and password
                string clinicPrefix = clinicRegistration.ClinicName.Length >= 5
    ? clinicRegistration.ClinicName.Substring(0, 5).ToLower()
    : clinicRegistration.ClinicName.ToLower();

                string contactSuffix = clinicRegistration.ClinicContactNumber.Length >= 4
                    ? clinicRegistration.ClinicContactNumber.Substring(clinicRegistration.ClinicContactNumber.Length - 4)
                    : clinicRegistration.ClinicContactNumber;

                string loginId = $"{clinicPrefix}_{contactSuffix}";
                string password = GenerateFormattedPassword(10);


                // Random 8-char password

                // Step 3: Save login credentials
                var loginEntity = new LoginEntity
                {
                    Username = loginId,
                    Password = password,
                    ClinicID = clinicRegistration.ClinicID // Assuming Id is set after CreateAsync
                };

                await _loginEntity.CreateAsync(loginEntity);
                // await SendLoginCredentialsEmailAsync(clinicRegistration.ClinicEmail, clinicRegistration.ClinicName, loginId, password);
                return Ok(new
                {
                    status = true,
                    message = "Clinic Registered successfully",
                    loginId,
                    password,

                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error In Registered Clinic");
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

        [HttpGet("GetClinicCount")]
        public async Task<IActionResult> GetClinicCount()
        {

            var count = await _context.ClinicRegistrationEntity.CountAsync();
            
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

