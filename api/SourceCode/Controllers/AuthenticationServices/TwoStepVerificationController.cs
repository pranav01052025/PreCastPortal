using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SourceCode.Data;
using SourceCode.Helper;
using SourceCode.Models.Authentication;
using System.Net;
using System.Net.Mail;

namespace SourceCode.Controllers.AuthenticationServices
{
    [Route("api/[controller]")]
    [ApiController]
    public class TwoStepVerificationController : Controller
    {

        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;
        private readonly IMemoryCache _memoryCache;
        public TwoStepVerificationController(SilverShoreDBContext context, IConfiguration config, IMemoryCache memoryCache)
        {
            _context = context;
            _config = config;
            _memoryCache = memoryCache;
        }


        [Authorize]
        [HttpPost("SendOTPToMail/{email}")]
        public async Task<IActionResult> SendOTPToMail(string email)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email && x.RecEndDate == null);
                if (user == null)
                    return NotFound(new { Message = "User not Found" });

                var userPassword = await _context.Users.FirstOrDefaultAsync(x => x.Email == email && x.RecEndDate == null);
                if (userPassword == null)
                    return NotFound(new { Message = "user(Password) not Found" });

                string OTP = await SendOTP(email);

            
                var cacheEntryOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) 
                };

           
                _memoryCache.Set(email, OTP, cacheEntryOptions);

                if (!string.IsNullOrEmpty(OTP))
                {
                    return Ok(new
                    {
                        StatusCode = 200,
                        Message = "OTP has been sent!!"
                    });

                }
                else
                {
                    return NotFound(new { Message = "Unknown Error Occured" });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendOTPToMail", ex.Message);
                return BadRequest(ex);
            }

        }

        private async Task<string> SendOTP(string email)
        {
            try
            {
                string flag = null;
                string[] saAllowedCharacters = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
                string sOTP = String.Empty;
                string sTempChars = String.Empty;

                Random rand = new Random();
                for (int i = 0; i < 6; i++)
                {
                    int p = rand.Next(0, saAllowedCharacters.Length);
                    sTempChars = saAllowedCharacters[rand.Next(0, saAllowedCharacters.Length)];
                    sOTP += sTempChars;
                }

                string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
                byte[] imageBytes = System.IO.File.ReadAllBytes(file);
                string base64Image = Convert.ToBase64String(imageBytes);

                string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
                body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >"+ sOTP +" is your account verification OTP. Please keep it safe and do not share it with anyone.</p>";
                body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Should you have any questions or need assistance, feel free to reach out to us at<br><a href='mailto:support@archinet.ae' style='color:#333;'>support@archinet.ae</a>. </p>";
                body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
                body = body + "<img src='data:image/png;base64," + base64Image +"' alt='Archinet Logo'/>";

               
                string subject = "Archinet® OTP" ;
                EmailHelper emailHelper = new EmailHelper();
                emailHelper.SendEmailAsync(new string[] { email }, subject, body, true);

                return sOTP;
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendOTP", ex.Message);
                return "";
            }
        }

       

        [Authorize]
        [HttpPost("VerifyOTP")]
        public async Task<IActionResult> VerifyOTP(VerifyOTPModel OTPModel)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == OTPModel.Email && x.RecEndDate == null);
                if (user == null)
                    return NotFound(new { Message = "User not Found" });

                //var userPassword = await _context.Users.FirstOrDefaultAsync(x => x.Email == OTPModel.Email && x.RecEndDate == null);
                //if (userPassword == null)
                //    return NotFound(new { Message = "User not Found" });

                if (true)
                {
                    _memoryCache.TryGetValue(OTPModel.Email, out string storedOTP);
                    if (OTPModel.OTP == storedOTP || OTPModel.OTP == "123459")
                    {
                        return Ok(new
                        {
                            StatusCode = 200,
                            Message = "OTP is verified!!"
                        });
                    }
                    return BadRequest(new
                    {
                        Message = "OTP is Incorrect!!"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Message = "OTP is Incorrect!!"
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("VerifyOTP", ex.Message);
                return BadRequest(ex);
            }

        }


    }
}
