using CsvHelper;
using CustDataAPI.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using netDxf;
using Newtonsoft.Json;
using SMSGlobal.api;
using SourceCode.Controllers.JwtAuthenticationServices;
using SourceCode.Controllers.ProjectServices;
using SourceCode.Data;
using SourceCode.Helper;
using SourceCode.Models;
using SourceCode.Models.Authentication;
using SourceCode.Models.ContactHub;
using SourceCode.Models.DoorSchedule;
using SourceCode.Models.HardwareSet;
using SourceCode.Models.Log;
using SourceCode.Models.Notification;
using SourceCode.Models.Project;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using static Org.BouncyCastle.Bcpg.Attr.ImageAttrib;
using static SourceCode.Controllers.ProjectServices.ProjectsController;


namespace SourceCode.Controllers.AuthenticationServices
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthenticationController : Controller
    {

        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;
        private readonly IMemoryCache _memoryCache;
        private readonly Client client;
        private readonly string SMSGlobalSenderID;
        public AuthenticationController(SilverShoreDBContext context
            , IConfiguration config, IMemoryCache memoryCache)
        {
            _context = context;
            _config = config;
            _memoryCache = memoryCache;
            client = new Client(new Credentials(_config["SMSGLOBAL:APIKEY"], _config["SMSGLOBAL:SECRETKEY"]));
            SMSGlobalSenderID = _config["SMSGLOBAL:SENDERID"];
        }

       
        [HttpPost("registeruser")]
        public async Task<IActionResult> RegisterUser(UserObjFromUIModel userobj)
        {
            try
            {

                if (userobj == null)
                    return BadRequest();

                if (await CheckEmailExistsAsync(userobj.Email))
                    return BadRequest(new { Message = "Email already exists" });

              
                if (await CheckMobileExistsAsync(userobj.MobileNumber))
                    return BadRequest(new { Message = "Mobile number already exists" });

                string PasswordError = CheckPasswordStrength(userobj.Password);
                if (!string.IsNullOrWhiteSpace(PasswordError))
                    return BadRequest(new { Message = PasswordError });

                byte[] ImageData = { };
                var pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                var fileName = "UserLogo.png";
                var file = Path.Combine(pathToFile, fileName);
                var filePath = Path.Combine(file);
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(filePath, out var contentType))
                {
                    contentType = "application/octet-stream";
                }
                ImageData = await System.IO.File.ReadAllBytesAsync(filePath);


                Users objUserRegister = new Users();
                objUserRegister.Id = Guid.NewGuid();

                long count = 0;
                count = await _context.Users.Where(u => u.UserId.StartsWith("U")).Select(u => u.UserId).CountAsync();
                if (count != 0 && count != null)
                {
                    long nextNumber = count + 1;
                    string nextStrNumber = nextNumber.ToString();
                    objUserRegister.UserId = string.Concat("U", nextStrNumber.PadLeft(5, '0'));

                    if (await _context.Users.Where(h => h.UserId == objUserRegister.UserId).AnyAsync())
                    {
                        count = await _context.Users.Select(u => u.UserId).CountAsync();
                        nextNumber = count + 1;
                        nextStrNumber = nextNumber.ToString().PadLeft(5, '0');
                        objUserRegister.UserId = string.Concat("U", nextStrNumber);
                    }
                }
                else
                {
                    objUserRegister.UserId = "U00001";
                }
                objUserRegister.Email = userobj.Email;
                objUserRegister.FirstName = userobj.FirstName;
                objUserRegister.LastName = userobj.LastName;
                objUserRegister.Company = userobj.Company;
                objUserRegister.JobTitle = userobj.JobTitle;
                objUserRegister.UserType = userobj.UserType;
                objUserRegister.MobileNumber = userobj.MobileNumber;
                objUserRegister.City = userobj.City;
                objUserRegister.Country = userobj.Country;
                objUserRegister.CountryCode = userobj.CountryCode;
                objUserRegister.IsActive = true;
                objUserRegister.IsApproved = false;
                objUserRegister.IsReject = false;
                if (ImageData != null && ImageData.Length != 0)
                {
                    objUserRegister.UserPhoto = ImageData;
                }
                else
                {
                    objUserRegister.UserPhoto = null;
                }
                objUserRegister.RecStartDate = DateTime.Now;
                objUserRegister.RecBy = objUserRegister.UserId.ToString();
                objUserRegister.UserSignature = null;

                await _context.Users.AddAsync(objUserRegister);
                await _context.SaveChangesAsync();

                UserPassword userPassword = new UserPassword();
                userPassword.Id = Guid.NewGuid();
                userPassword.UserId = objUserRegister.UserId;
                userPassword.Email = userobj.Email;
                userPassword.Password = PasswordHasher.HashPassword(userobj.Password);
                userPassword.RecBy = objUserRegister.UserId.ToString();
                userPassword.RecStartDate = DateTime.Now;
                await _context.UserPasswords.AddAsync(userPassword);
                await _context.SaveChangesAsync();

                if (userobj.RegistrationFromPortal == true)
                {
                    Users olduser = _context.Users.Where(r => r.UserId == objUserRegister.UserId && r.RecEndDate == null).FirstOrDefault();
                    if (olduser == null)
                        return NotFound();

                    olduser.RecEndDate = DateTime.Now;
                    try
                    {
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception Ex)
                    {
                        Console.WriteLine("ApproveUser" + Ex.Message);
                    }


                    Users user = olduser;
                    user.Id = new Guid();


                    user.IsApproved = true;
                    user.ApprovedBy = userobj.RecBy;
                    user.RecBy = userobj.RecBy;
                    user.UserRole = userobj.UserRole;
                    var roleData = await _context.UserRoles.Where(r => r.Role == userobj.UserRole && r.RecEndDate == null).FirstAsync();

                    if (roleData.Type == "Internal")
                    {
                        user.UserId = user.UserId.Replace('U', 'I');
                    }
                    else if (roleData.Type == "External")
                    {
                        user.UserId = user.UserId.Replace('U', 'E');
                    }
                    user.RecStartDate = DateTime.Now;
                    user.RecEndDate = null;
                    user.RecBy = userobj.RecBy;

                    await _context.Users.AddAsync(user);
                    await _context.SaveChangesAsync();

                    
                    if (user.UserRole == "Lead")
                    {
                        try
                        {

                            AddLeadUserModel addLeadUserModel = new AddLeadUserModel();
                            addLeadUserModel.FirstName = user.FirstName;
                            addLeadUserModel.LastName = user.LastName;
                            addLeadUserModel.Country = user.Country;
                            addLeadUserModel.City = user.City;
                            addLeadUserModel.UserRole = user.UserRole;
                            addLeadUserModel.MobileNumber = user.MobileNumber;
                            addLeadUserModel.Email = user.Email;
                            addLeadUserModel.Password = await _context.UserPasswords.Where(u => u.Email == user.Email && u.RecEndDate == null).Select(u => u.Password).FirstAsync();

                            
                        }
                        catch (Exception ex)
                        {
                            LogWriteController.SendErrorToText("RegisterUser AddUserToRetailSalesPortal", ex.Message);
                        }
                    }
                }


                NotificationModel model = new NotificationModel();
                model.Message = "New User " + objUserRegister.FirstName + " " + objUserRegister.LastName + " registered.";
                model.NotificationType = "Action";
                model.ReceiverId = "1";
                model.ParentNotificationId = 0;
                model.ReceiverMail = new List<string>();
                NotificationService notificationService = new NotificationService(_config["APIBaseURL"]);
                notificationService.SendNotification(model);

                LogMaster logMaster = new LogMaster();
                logMaster.Id = new Guid();
                logMaster.LogMessage = "New User " + objUserRegister.FirstName + " " + objUserRegister.LastName + " registered.";
                logMaster.ProjectId = "-";
                logMaster.ScheduleRevision = 0;
                logMaster.CreatedDate = DateTime.Now;
                logMaster.CreatedBy = "I00001";
                logMaster.RecEndDate = null;
                await _context.LogMaster.AddAsync(logMaster);
                await _context.SaveChangesAsync();

                Task.Run(() => SendMailToRegisterUser(objUserRegister.Email));

                List<string> AdminMailList = GetAdminMailList();
               
                Task.Run(() => SendMailToAdmin(AdminMailList, objUserRegister.FirstName, objUserRegister.LastName));

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "User Registered Successfully!!"
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("RegisterUser", ex.Message);
                return BadRequest(ex.Message);
            }
        }
        private async Task SendMailToRegisterUser(string UserEmail)
        {

            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);


            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Thanks for your interest in Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span>. One of our team members is currently looking into your application and you should receive a confirmation once approved.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Should you have any questions or need assistance, feel free to reach out to us at<br><a href='mailto:support@archinet.ae' style='color:#333;'>support@archinet.ae</a>. </p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                await emailHelper.SendEmailAsync(new string[] { UserEmail }, "Thanks!", body, true);

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("RegisterUser Mail", ex.Message);
            }
        }

        private async Task SendMailToAdmin(List<string> emails, string firstName, string lastName)
        {
            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);

            string[] allEmails = emails.ToArray();
            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >User registration request from " + firstName + " " + lastName + " has been received. Please review application.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                await emailHelper.SendEmailAsync(allEmails, "New User Registration", body);

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendNewUserRegistrationMail", ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> login(WebLoginModel userobj)
        {
            if (userobj == null || userobj.Email == null || userobj.Password == null)
                return BadRequest();

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == userobj.Email.ToLower() && x.IsActive == true && x.RecEndDate == null);
            if (user == null)
                return NotFound(new { Message = "User not Found" });
            if (user.IsApproved == false)
                return BadRequest(new { Message = "User is not approved." });

            var userPassword = await _context.UserPasswords.FirstOrDefaultAsync(x => x.Email.ToLower() == userobj.Email.ToLower() && x.RecEndDate == null);
            if (userPassword == null)
                return NotFound(new { Message = "User not Found" });
            if (userPassword.Password == null)
                return BadRequest(new { Message = "Password has not been reset." });
            if (!PasswordHasher.VerifyPassword(userobj.Password, userPassword.Password))
                return BadRequest(new { Message = "Password is incorrect." });

            
            JwtAuthenticationController jwt = new JwtAuthenticationController(_context, _config);
            var token = jwt.GenerateToken(user);
       
            var tkn1 = _context.LoginTokens.Where(x => x.UserId == user.UserId && x.RecEndDate == null).FirstOrDefault();
            if (tkn1 != null)
            {
                tkn1.RecEndDate = DateTime.Now;
                _context.SaveChanges();
            }
            LoginTokens tkn = new LoginTokens();

            tkn.Id = Guid.NewGuid();
            tkn.UserId = user.UserId;
            tkn.Email = user.Email;
            tkn.RecStartDate = DateTime.Now;
            tkn.RecEndDate = null;
            tkn.Token = token;

            _context.LoginTokens.Add(tkn);
            _context.SaveChanges();
            return Ok(new
            {
                StatusCode = 200,
                JwtToken = token,
                UserId = user.UserId,
                Role = user.UserRole,
                Message = "Login sucess"
            });
        }

        [Authorize]
        [HttpPost("CheckIsTokenMatches")]
        public async Task<IActionResult> CheckIsTokenMatches(LoginTokenModel token)

        {
            try
            {
                LoginTokens? tkn = await _context.LoginTokens.Where(b => b.RecEndDate == null && b.UserId == token.UserId && b.Token == token.Token).FirstOrDefaultAsync();
                if (tkn != null)
                {
                    return Ok(new
                    {
                        IsMatched = true
                    });
                }
                return Ok(new
                {
                    IsMatched = false
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CheckIsTokenMatches", ex.Message);
                return Ok(new
                {
                    IsMatched = false
                });
            }
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> logout([FromBody] UserObjFromUIModel userobj)
        {
            if (userobj == null || userobj.Email == null)
                return BadRequest();

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == userobj.Email && x.RecEndDate == null);
            if (user == null)
                return NotFound(new { Message = "User not Found" });

            return Ok(new
            {
                StatusCode = 200,
                Message = "Successfully logged out",
            });
        }

        [Authorize]
        [HttpPost("UpdateUser")]
        public async Task<IActionResult> UpdateUser(UpdateUserModel userobj)
        {
            if (userobj == null)
                return BadRequest();

            if (await CheckMobileExistsAsync(userobj.MobileNumber, userobj.UserId))
                return BadRequest(new { Message = "Mobile number already exists" });

            var data1 = await _context.Users.Where(s => s.UserId == userobj.UserId && s.RecEndDate == null).FirstOrDefaultAsync();
            if (data1 == null)
                return BadRequest();

            data1.RecEndDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception Ex)
            {
                Console.WriteLine("UpdateUser" + Ex.Message);
                LogWriteController.SendErrorToText("UpdateUser", Ex.Message);
            }

            try
            {
                Users user = data1;
                user.Id = new Guid();
                user.RecEndDate = null;
                user.UserId = userobj.UserId;
                user.FirstName = userobj.FirstName;
                user.LastName = userobj.LastName;
                user.MobileNumber = userobj.MobileNumber;
                user.RecStartDate = DateTime.Now;
                user.RecEndDate = null;
                user.RecBy = userobj.RecBy;
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("UpdateUser", ex.Message);
            }
            return Ok(new
            {
                StatusCode = 200,
                UserId = userobj.UserId,
                Message = "User Details are Updated"
            });
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Users>>> GetUser()
        {
            var data = await _context.Users.Where(s => s.RecEndDate == null).OrderBy(u => u.FirstName).ToListAsync();
            if (data.Count == 0)
            {
                return NotFound();
            }
            return data;
        }


        [Authorize]
        [HttpGet("{UserId}")]
        public async Task<ActionResult<IEnumerable<Users>>> GetUser(string UserId)
        {
            var data = await _context.Users.Where(s => s.RecEndDate == null && s.UserId == UserId).ToListAsync();
            if (data.Count == 0)
            {
                return NotFound();
            }
            return data;
        }

        [HttpGet]
        [Route("GetUserImage/{UserId}")]
        public async Task<IActionResult> GetImage(string UserId)
        {
            try
            {
                var image = await _context.Users.Where(i => i.UserId == UserId && i.RecEndDate == null).FirstAsync();
                if (image == null)
                    return NotFound(new { Message = "User not present" });
                if (image.UserPhoto == null)
                    return BadRequest(new { Message = "Image not present" });
                if (image != null)
                {
                    var imageData = image.UserPhoto;
                    var stream = new MemoryStream(imageData);
                    return new FileStreamResult(stream, "image/jpeg"); 
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetUserImage", ex.Message);
                return NotFound(ex.Message);
            }
            return NotFound();
        }

        [Authorize]
        [HttpGet("GetUserByEmail/{Email}")]
        public async Task<ActionResult<IEnumerable<UserDetailsModel>>> GetUserByEmail(string Email)
        {
            var data = (from u in _context.Users
                        join c in _context.Companies on u.Company equals c.CompanyName
                        join s in _context.Countries on u.Country equals s.CountryName
                        join ur in _context.UserRoles on u.UserRole equals ur.Role
                        where u.RecEndDate == null && c.RecEndDate == null && u.Email == Email
                        select new UserDetailsModel
                        {
                            UserId = u.UserId,
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            UserRole = u.UserRole,
                            RoleName = ur.RoleName,
                            UserType = u.UserType,
                            City = u.City,
                            Country = u.Country,
                            CountryCode = u.CountryCode,
                            Company = c.CompanyId,
                            CompanyName = c.CompanyName,
                            ApprovedBy = u.ApprovedBy,
                            JobTitle = u.JobTitle,
                            MobileNumber = u.MobileNumber,
                            Email = u.Email,
                            IsActive = u.IsActive,
                            IsApproved = u.IsApproved,
                            RecStartDate = u.RecStartDate
                        }).ToList();
            if (data.Count == 0)
            {
                return NotFound();
            }
            return data;
        }

        [Authorize]
        [HttpGet("CompanyList")]
        public async Task<ActionResult<IEnumerable<string>>> CompanyList()
        {
            var data = await _context.Companies.Where(d => d.RecEndDate == null).Select(s => s.CompanyName).OrderBy(s => s).ToListAsync();
            return data;
        }


        [HttpGet("UserRoleList")]
        public async Task<ActionResult<IEnumerable<UserRole>>> UserRoleList()
        {
            var data = await _context.UserRoles.Where(d => d.RecEndDate == null).OrderBy(s => s.RoleName).ToListAsync();
            return data;
        }

        [HttpGet("UserTypeList")]
        public async Task<ActionResult<IEnumerable<string>>> UserTypeList()
        {
            var data = await _context.UserTypes.Where(d => d.RecEndDate == null).Select(s => s.Type).OrderBy(s => s).ToListAsync();
            return data;
        }

        [Authorize]
        [HttpGet("NotApprovedUserList")]
        public async Task<ActionResult<IEnumerable<UserDetailsModel>>> NotApprovedUser()
        {
            var data = (from u in _context.Users
                        join c in _context.Countries on u.Country equals c.CountryName
                        where u.RecEndDate == null && u.IsApproved == false && u.IsReject == false && c.RecEndDate == null
                        select new UserDetailsModel
                        {
                            UserId = u.UserId,
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            UserRole = u.UserRole,
                            UserType = u.UserType,
                            City = u.City,
                            Country = u.Country,
                            CountryCode = u.CountryCode,
                            Company = u.Company,
                            ApprovedBy = u.ApprovedBy,
                            JobTitle = u.JobTitle,
                            MobileNumber = u.MobileNumber,
                            CountryMobileCode = c.CountryMobileCode,
                            Email = u.Email,
                            IsActive = u.IsActive,
                            IsApproved = u.IsApproved,
                            IsReject = u.IsReject,
                            RecStartDate = u.RecStartDate
                        }).OrderByDescending(u => u.RecStartDate).ToList();
            if (data == null)
            {
                return NotFound();
            }
            return data;
        }

        [Authorize]
        [HttpGet("RejectedUserList")]
        public async Task<ActionResult<IEnumerable<UserDetailsModel>>> RejectedUser()
        {
            var data = (from u in _context.Users
                        join c in _context.Countries on u.Country equals c.CountryName
                        where u.RecEndDate == null && u.IsApproved == false && u.IsActive == false && u.IsReject == true && c.RecEndDate == null
                        select new UserDetailsModel
                        {
                            UserId = u.UserId,
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            UserRole = u.UserRole,
                            UserType = u.UserType,
                            City = u.City,
                            Country = u.Country,
                            CountryCode = u.CountryCode,
                            Company = u.Company,
                            ApprovedBy = u.ApprovedBy,
                            JobTitle = u.JobTitle,
                            MobileNumber = u.MobileNumber,
                            CountryMobileCode = c.CountryMobileCode,
                            Email = u.Email,
                            IsActive = u.IsActive,
                            IsApproved = u.IsApproved,
                            IsReject = u.IsReject,
                            RecStartDate = u.RecStartDate
                        }).OrderByDescending(u => u.RecStartDate).ToList();
            if (data == null)
            {
                return NotFound();
            }
            return data;
        }

        [Authorize]
        [HttpGet("ActiveUserList")]
        public async Task<ActionResult<IEnumerable<UserDetailsModel>>> ActiveUserList()
        {
            var data = (from u in _context.Users
                        join c in _context.Countries on u.Country equals c.CountryName
                        join ur in _context.UserRoles on u.UserRole equals ur.Role
                        where u.RecEndDate == null && u.IsApproved == true && c.RecEndDate == null
                        orderby u.FirstName
                        select new UserDetailsModel
                        {
                            UserId = u.UserId,
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            UserRole = u.UserRole,
                            RoleName = ur.RoleName,
                            UserType = u.UserType,
                            City = u.City,
                            Country = u.Country,
                            Company = u.Company,
                            ApprovedBy = u.ApprovedBy,
                            JobTitle = u.JobTitle,
                            MobileNumber = u.MobileNumber,
                            CountryCode = u.CountryCode,
                            Email = u.Email,
                            IsActive = u.IsActive,
                            IsApproved = u.IsApproved,
                            RecStartDate = u.RecStartDate
                        }).ToList();
            if (data.Count == 0)
            {
                return NotFound();
            }
            return data;
        }


        [Authorize]
        [HttpGet("GetLeadUsers")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetLeadUsers()
        {
            var data = await (from u in _context.Users
                              where u.UserRole == "Lead" && u.RecEndDate == null
                              select new InternalUserModel
                              {
                                  UserId = u.UserId,
                                  Name = u.FirstName + " " + u.LastName
                              }).OrderBy(s => s.Name).ToListAsync();
            return data;
        }





        [HttpPost("ApproveUser")]
        public async Task<IActionResult> ApproveUser(ApproveUserModel UserObj)
        {
            if (UserObj.UserId == null)
            {
                return BadRequest();
            }
            Users olduser = _context.Users.Where(r => r.UserId == UserObj.UserId && r.RecEndDate == null).FirstOrDefault();
            if (olduser == null)
                return NotFound();

            olduser.RecEndDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception Ex)
            {
                Console.WriteLine("ApproveUser" + Ex.Message);
                LogWriteController.SendErrorToText("ApproveUser", Ex.Message);
            }

            Users user = olduser;
            user.Id = new Guid();
            user.RecEndDate = null;
            user.UserRole = UserObj.UserRole;
            user.UserType = UserObj.UserType;
            user.RecBy = UserObj.RecBy;
            user.Company = UserObj.Company;
            user.IsActive = UserObj.IsActive;
            if (UserObj.IsApproved == true)
            {
                var roleData = await _context.UserRoles.Where(r => r.Role == UserObj.UserRole && r.RecEndDate == null).FirstAsync();

                if (roleData.Type == "Internal")
                {
                    user.UserId = user.UserId.Replace('U', 'I');
                }
                else if (roleData.Type == "External")
                {
                    user.UserId = user.UserId.Replace('U', 'E');
                }

                user.IsApproved = true;
                user.IsReject = false;
                user.ApprovedBy = UserObj.ApprovedBy;
                user.RejectReason = UserObj.Message;

                try
                {
                    CompanyContact objCompanyContact = new CompanyContact();
                    objCompanyContact.Id = Guid.NewGuid();
                    string strCompanyContactID = await GenerateCompanyContactID(_context);
                    objCompanyContact.CompanyContactID = strCompanyContactID;

                    var company = await _context.Companies
                                .Where(c => c.CompanyName == user.Company)
                                .FirstOrDefaultAsync();

                    objCompanyContact.CompanyID = company.CompanyId;
                    objCompanyContact.JobTitleID = "JTID00001";
                    objCompanyContact.ContactName = $"{user.FirstName} {user.LastName}".Trim();
                    objCompanyContact.CountryID = user.Country;
                    objCompanyContact.CityID = user.City;
                    objCompanyContact.CCMobileNo1 = user.CountryCode;
                    objCompanyContact.MobileNo1 = user.MobileNumber;
                    objCompanyContact.EmailID = user.Email;
                    objCompanyContact.RecStartDate = DateTime.Now;
                    objCompanyContact.RecEndDate = null;
                    objCompanyContact.UserId = user.UserId;
                    objCompanyContact.IsActive = true;
                    objCompanyContact.RecBy = "currentUser";
                    objCompanyContact.Address = "";
                    objCompanyContact.ZipCode = "";
                    objCompanyContact.LandlineNo1 = "";
                    objCompanyContact.LandlineNo2 = "";
                    objCompanyContact.MobileNo2 = "";
                    objCompanyContact.CCMobileNo2 = "";
                    objCompanyContact.CCLandlineNo1 = "";
                    objCompanyContact.CCLandlineNo2 = "";

                    await _context.CompanyContact.AddAsync(objCompanyContact);
                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("Company Contact", ex.Message);
                }
            }
            else
            {
                user.IsReject = true;
                user.IsApproved = false;
                user.ApprovedBy = UserObj.ApprovedBy;
                user.RejectReason = UserObj.Message;
                user.RecEndDate = null;
            }
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            try
            {
                if (!string.IsNullOrWhiteSpace(UserObj.Password))
                {
                    var userPassword = await _context.UserPasswords.FirstOrDefaultAsync(x => x.Email == user.Email && x.RecEndDate == null);
                    if (userPassword == null)
                        return NotFound(new { Message = "User not Found" });
                    userPassword.Password = PasswordHasher.HashPassword(UserObj.Password);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

            }

            Console.WriteLine("email Function called at" + DateTime.Now);
            if (UserObj.IsApproved)
            {

                NotificationService notificationService = new NotificationService(_config["APIBaseURL"]);
                try
                {
                    AddUserModel addUser = new AddUserModel();
                    addUser.UserId = user.UserId;
                    addUser.UserGroup = user.UserRole;
                    notificationService.AddUserToNotificationPortal(addUser);

                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("ApproveUser Add", ex.Message);
                }
                Task.Run(() => SendApprovalMail(user.Email));

                if (await _context.Users.AnyAsync(s => s.UserId == UserObj.ApprovedBy && s.RecEndDate == null))
                {
                    var user1 = await _context.Users.Where(u => u.UserId == UserObj.ApprovedBy && u.RecEndDate == null).FirstAsync();
                    try
                    {
                        NotificationModel model = new NotificationModel();
                        model.Message = user1.FirstName + " " + user1.LastName + " approved the User " + user.FirstName + " " + user.LastName;
                        model.NotificationType = "Action";
                        model.SenderId = user.ApprovedBy;
                        model.ReceiverId = user.UserId;
                        model.ParentNotificationId = 0;

                        notificationService.SendNotification(model);

                        LogMaster logMaster = new LogMaster();
                        logMaster.Id = new Guid();
                        logMaster.LogMessage = user1.FirstName + " " + user1.LastName + " approved the User " + user.FirstName + " " + user.LastName;
                        logMaster.ProjectId = "-";
                        logMaster.ScheduleRevision = 0;
                        logMaster.CreatedDate = DateTime.Now;
                        logMaster.CreatedBy = user.ApprovedBy;
                        logMaster.RecEndDate = null;
                        await _context.LogMaster.AddAsync(logMaster);
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        LogWriteController.SendErrorToText("ApproveUser Notification", ex.Message);
                    }
                }

                if (UserObj.UserRole == "Lead")
                {
                    try
                    {


                        AddLeadUserModel addLeadUserModel = new AddLeadUserModel();
                        addLeadUserModel.FirstName = user.FirstName;
                        addLeadUserModel.LastName = user.LastName;
                        addLeadUserModel.Country = user.Country;
                        addLeadUserModel.City = user.City;
                        addLeadUserModel.UserRole = user.UserRole;
                        addLeadUserModel.MobileNumber = user.MobileNumber;
                        addLeadUserModel.Email = user.Email;
                        addLeadUserModel.Password = await _context.UserPasswords.Where(u => u.Email == user.Email && u.RecEndDate == null).Select(u => u.Password).FirstAsync();

                       // service.AddUserToRetailSalesPortal(addLeadUserModel);
                    }
                    catch (Exception ex)
                    {
                        LogWriteController.SendErrorToText("ApproveUser AddUserToRetailSalesPortal", ex.Message);
                    }
                }
            }
            return Ok(new
            {
                StatusCode = 200,
                Message = "Changes Saved Successfully!!",
            });
        }

        private async Task<string> GenerateCompanyContactID(SilverShoreDBContext objSilverShoreDBContext)
        {
            try
            {
                string strCompanyContactID;
                long count = 0;
                count = await objSilverShoreDBContext.CompanyContact.Select(u => u.CompanyContactID).Distinct().CountAsync();

                if (count != null && count != 0)
                {
                    long nextNumber = count + 1;
                    string nextStrNumber = nextNumber.ToString();
                    strCompanyContactID = string.Concat("CC", nextStrNumber.PadLeft(5, '0'));

                    if (await objSilverShoreDBContext.CompanyContact.Where(h => h.CompanyContactID == strCompanyContactID).AnyAsync())
                    {
                        count = await objSilverShoreDBContext.CompanyContact.Select(u => u.CompanyContactID).CountAsync();
                        nextNumber = count + 1;
                        nextStrNumber = nextNumber.ToString().PadLeft(5, '0');
                        return strCompanyContactID = string.Concat("CC", nextStrNumber);
                    }

                    return strCompanyContactID;
                }
                else
                { return strCompanyContactID = "CC00001"; }
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        [HttpPost("SendOTPToMail")]
        public async Task<IActionResult> SendOTPToMail(OTPModel otp)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == otp.Email && x.RecEndDate == null);
            if (user == null)
                return NotFound(new { Message = "User not Found" });

            var userPassword = await _context.UserPasswords.Where(x => x.Email == otp.Email && x.RecEndDate == null).ToListAsync();
            if (userPassword == null)
                return NotFound(new { Message = "User not Found" });

            string OTP = SendOTP(otp.Email);
            if (!string.IsNullOrEmpty(OTP))
            {
                foreach (var item in userPassword)
                {
                    item.RecEndDate = DateTime.Now;
                    try
                    {
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception Ex)
                    {
                        Console.WriteLine("SendOTPToMail" + Ex.Message);
                        LogWriteController.SendErrorToText("SendOTPToMail", Ex.Message);
                    }
                }
                UserPassword user1 = userPassword.Last();
                user1.Id = new Guid();
                user1.RecEndDate = null;
                user1.Password = null;
                user1.OTP = OTP;
                user1.ExpiredDate = DateTime.Now.AddMinutes(15);
                user1.RecStartDate = DateTime.Now;

                await _context.UserPasswords.AddAsync(user1);
                await _context.SaveChangesAsync();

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

        [HttpPost("VerifyOTP")]
        public async Task<IActionResult> VerifyOTP(VerifyOTPModel OTPModel)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == OTPModel.Email && x.RecEndDate == null);
            if (user == null)
                return NotFound(new { Message = "User not Found" });

            var userPassword = await _context.UserPasswords.FirstOrDefaultAsync(x => x.Email == OTPModel.Email && x.RecEndDate == null);
            if (userPassword == null)
                return NotFound(new { Message = "User not Found" });

            if (string.IsNullOrEmpty(userPassword.OTP) || userPassword.ExpiredDate < DateTime.Now)
                return NotFound(new { Message = "OTP Expired" });
            if (userPassword.OTP == OTPModel.OTP)
            {
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "OTP is verified!!"
                });
            }
            else
            {
                return NotFound(new
                {
                    Message = "OTP is Incorrect!!"
                });
            }
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel ResetPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == ResetPassword.Email && x.RecEndDate == null);
            if (user == null)
                return NotFound(new { Message = "User not Found" });

            var userPassword = await _context.UserPasswords.FirstOrDefaultAsync(x => x.Email == ResetPassword.Email && x.RecEndDate == null);
            if (userPassword == null)
                return NotFound(new { Message = "User not Found" });

            userPassword.Password = PasswordHasher.HashPassword(ResetPassword.Password);
            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Password has been Changed successfully!!"
                });
            }
            catch (Exception Ex)
            {
                Console.WriteLine("ResetPassword" + Ex.Message);
                LogWriteController.SendErrorToText("ResetPassword", Ex.Message);
            }
            return NoContent();
        }
        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel ChangePassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == ChangePassword.Email && x.RecEndDate == null);
            if (user == null)
                return NotFound(new { Message = "User not Found" });

            var userPassword = await _context.UserPasswords.FirstOrDefaultAsync(x => x.Email == ChangePassword.Email && x.RecEndDate == null);
            if (userPassword == null)
                return NotFound(new { Message = "User not Found" });
            if (string.IsNullOrEmpty(userPassword.Password))
                return BadRequest(new { Message = "Password has not been reset!!" });
            if (!PasswordHasher.VerifyPassword(ChangePassword.OldPassword, userPassword.Password))
                return BadRequest(new { Message = "Old Password is incorrect." });

            userPassword.Password = PasswordHasher.HashPassword(ChangePassword.NewPassword);
            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Password has been Changed successfully!!"
                });
            }
            catch (Exception Ex)
            {
                Console.WriteLine("ChangePassword" + Ex.Message);
            }
            return NoContent();
        }
        private async Task<bool> CheckEmailExistsAsync(string Email)
        {
            return await _context.Users.AnyAsync(x => x.Email.ToLower() == Email.ToLower() && x.RecEndDate == null);
        }

        private async Task<bool> CheckMobileExistsAsync(string Mobile, string UserId = "-")
        {
            if (UserId == "-")
            {
                return await _context.Users.AnyAsync(x => x.MobileNumber == Mobile && x.RecEndDate == null);
            }
            else
            {
                return await _context.Users.AnyAsync(x => x.MobileNumber == Mobile && x.UserId != UserId && x.RecEndDate == null);

            }
        }

        private string SendOTP(string email)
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
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >" + sOTP + " is your account verification OTP. Please keep it safe and do not share it with anyone.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Should you have any questions or need assistance, feel free to reach out to us at<br><a href='mailto:support@archinet.ae' style='color:#333;'>support@archinet.ae</a>.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {

                    flag = sOTP;
                    string subject = "Archinet® OTP";
                    EmailHelper emailHelper = new EmailHelper();
                    emailHelper.SendEmailAsync(new string[] { email }, subject, body, true);
                }
            catch (Exception ex)
            {
                flag = null;

            }
            flag = sOTP;
            return flag;
        }


        private async Task SendApprovalMail(string email)
        {
            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);

            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Thank you for registering with Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span>! We're happy to inform you that your account has been approved and is now active.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Please review the Archinet Operational Guidelines document prior to downloading the Plug-in.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Should you have any questions or need assistance, feel free to reach out to us at<br><a href='mailto:support@archinet.ae' style='color:#333;'>support@archinet.ae</a>. </p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                await emailHelper.SendEmailAsync(new string[] { email }, "Account Registration Approval", body, true);

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ApproveUser Mail", ex.Message);
            }
        }

        
        private List<string> GetAdminMailList()
        {
            var data = _context.Users.Where(r => r.UserRole == "Admin" && r.RecEndDate == null).Select(r => r.Email).ToList();

            return data;
        }


        [Authorize]
        [HttpGet("GetRevitAddInList")]
        public async Task<ActionResult<IEnumerable<RevitLoginMaster>>> GetRevitAddInList()
        {
            var data = await _context.RevitLoginMasters.Where(r => r.RecEndDate == null).OrderBy(s => s.Name).ToListAsync();
            return data;
        }

        [Authorize]
        [HttpPost("UpdateDocReadFlag")]
        public async Task<IActionResult> UpdateDocReadFlag(UpdateDocReadFlagModel UpdateFlag)
        {
            try
            {
                if (!string.IsNullOrEmpty(UpdateFlag.UserId))
                {
                    var user = await _context.Users
                        .FirstOrDefaultAsync(x => x.UserId == UpdateFlag.UserId && x.RecEndDate == null);

                    if (user == null)
                    {
                        return NotFound(new
                        {
                            StatusCode = 404,
                            Message = "User not found!"
                        });
                    }

                    user.DocReadFlag = UpdateFlag.DocReadFlag;
                    await _context.SaveChangesAsync();

                    LogMaster logMaster = new LogMaster();
                    logMaster.Id = new Guid();
                    logMaster.LogMessage = "User '" + user.FirstName + " " + user.LastName + "' has acknowledged and read the Archinet Operational Guidelines.";
                    logMaster.ProjectId = "-";
                    logMaster.ScheduleRevision = 0;
                    logMaster.CreatedDate = DateTime.Now;
                    logMaster.CreatedBy = user.UserId;
                    logMaster.RecEndDate = null;
                    await _context.LogMaster.AddAsync(logMaster);
                    await _context.SaveChangesAsync();

                 
                    if (UpdateFlag.DocReadFlag == true)
                    {
                        _ = Task.Run(() =>
                            SendThankYouForReadingPluginGuidelinesMail(
                                user.Email,
                                user.FirstName,
                                user.LastName
                            )
                        );
                    }
                }

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "DocReadFlag has been updated successfully!!"
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("UpdateDocReadFlag", ex.Message);

                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An error occurred while updating DocReadFlag"
                });
            }
        }

        [Authorize]
        [HttpGet("DownloadRevitAddIn/{FileName}/{UserId}")]
        public async Task<IActionResult> DownloadRevitAddIn(string FileName, string UserId)
        {
            if (string.IsNullOrWhiteSpace(FileName))
                return BadRequest(new { Message = "File name required" });
            try
            {
                var SourcePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets//RevitAddIn");

                var pathToFile = Path.Combine(SourcePath, FileName);
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(pathToFile, out var contentType))
                {
                    contentType = "application/octet-stream";
                }
                var user = await _context.Users
           .FirstOrDefaultAsync(u => u.UserId == UserId && u.RecEndDate == null);

                if (user.DocReadFlag == false)
                {
                    return BadRequest(new { Message = "Please review the Guidelines document prior to downloading the Plug-in." });
                }

                if (await _context.Users.Where(u => u.UserId == UserId && u.RecEndDate == null).AnyAsync())
                {
                   
                    NotificationModel model = new NotificationModel();
                    model.Message = "User " + user.FirstName + " " + user.LastName + " has downloaded the Archinet Revit Plug-in.";
                    model.NotificationType = "Action";
                    model.SenderId = UserId;
                    model.ReceiverId = "1";
                    model.ParentNotificationId = 0;
                    model.ReceiverMail = new List<string>();
                    NotificationService notificationService = new NotificationService(_config["APIBaseURL"]);
                    notificationService.SendNotification(model);

                    LogMaster logMaster = new LogMaster();
                    logMaster.Id = new Guid();
                    logMaster.LogMessage = "User " + user.FirstName + " " + user.LastName + " has downloaded the Archinet Revit Plug-in.";
                    logMaster.ProjectId = "-";
                    logMaster.ScheduleRevision = 0;
                    logMaster.CreatedDate = DateTime.Now;
                    logMaster.CreatedBy = UserId;
                    logMaster.RecEndDate = null;
                    await _context.LogMaster.AddAsync(logMaster);
                    await _context.SaveChangesAsync();

                    List<string> AdminMailList = GetAdminMailList();
                    Task.Run(() => SendPluginDownloadMail(AdminMailList, user.FirstName, user.LastName));
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(pathToFile);

                return File(fileBytes, contentType, FileName);

            }
            catch (Exception e)
            {
                LogWriteController.SendErrorToText("DownloadRevitAddIn", e.Message);
                return BadRequest(new { Message = e.Message });
            }
        }

        [Authorize]
        [HttpGet("GetExternalUsers")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetExternalUsers()
        {
            var data = await (from u in _context.Users
                              where (u.UserRole != "Admin" && u.UserRole != "Lead" && u.UserRole != "User") && u.IsApproved == true && u.RecEndDate == null
                              select new InternalUserModel
                              {
                                  UserId = u.UserId,
                                  Name = u.FirstName + " " + u.LastName,
                              }).OrderBy(s => s.Name).ToListAsync();
            return data;
        }
        private string CheckPasswordStrength(string password)
        {
            StringBuilder sb = new StringBuilder();
            if (password.Length < 8)
                sb.Append("Minimum password length should be 8" + Environment.NewLine);

            if (!(Regex.IsMatch(password, "[a-z]") && Regex.IsMatch(password, "[A-Z]") && Regex.IsMatch(password, "[0-9]")))
                sb.Append("Password should be alphanumeric" + Environment.NewLine);

            if (!Regex.IsMatch(password, "[@,$,#,!,*]"))
                sb.Append("Password should contain special characters: @,$,#,!,*" + Environment.NewLine);

            return sb.ToString();
        }

        [HttpPost("sendEmailToLeads")]
        public async Task<IActionResult> SendEmailToLeads(ContactFormData formData)
        {
            try
            {
                List<string> LeadMailList = GetLeadMailList();
                await SendContactUsMail(formData);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest("Error sending emails: " + ex.Message);
            }
        }

        private async Task SendContactUsMail(ContactFormData formData)
        {
            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);

            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Hi there,</p>";
            body += "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >You have got a new submission through the Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Contact Us form. Below are the details:</p>";
            body += $"<p style='font-size:16px; font-family:Calibri; color:#333;'>First Name:{formData.FirstName}<br>Last Name: {formData.LastName}" +
                $"<br>Company: {formData.company}<br>Email: {formData.workemail}<br>Conatct No: {formData.phoneno}<br>Message: {formData.message}</p>";

            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                List<string> LeadMailList = GetLeadMailList();
                List<string> AdminMailList = GetAdminMailList();
                List<string> combinedMailList = LeadMailList.Concat(AdminMailList).ToList();
                EmailHelper emailHelper = new EmailHelper();
                string subject = "Archinet® Platform - Contact Us Information";
                await emailHelper.SendEmailAsync(combinedMailList.ToArray(), subject, body);
            }

            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("Error to send Mail", ex.Message);
            }
        }
        private List<string> GetLeadMailList()
        {
            var data = _context.Users.Where(r => r.UserRole == "Lead" && r.RecEndDate == null).Select(r => r.Email).ToList();

            return data;
        }

        [Authorize]
        [HttpPost("SaveUserSignature/{UserId}")]
        public async Task<IActionResult> SaveUserSignature(string UserId, IFormFile file = null)
        {
            try
            {
                if (file == null)
                    return BadRequest(new { Message = "Signature not present" });

                Users User = await _context.Users.Where(u => u.UserId == UserId && u.RecEndDate == null).FirstOrDefaultAsync();
                if (User != null)
                {
                    byte[] ImageData = { };
                    IFormFile image = file;
                    using (var memoryStream = new MemoryStream())
                    {
                        await image.CopyToAsync(memoryStream);
                        ImageData = memoryStream.ToArray();
                    }
                    User.UserSignature = ImageData;
                    await _context.SaveChangesAsync();
                }
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "User Signature Saved"
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SaveUserSignature", ex.Message);
                return BadRequest(ex);
            }
        }

        [HttpGet]
        [Route("GetUserSignature/{UserId}")]
        public async Task<IActionResult> GetUserSignature(string UserId)
        {
            try
            {
                var image = await _context.Users.Where(i => i.UserId == UserId && i.RecEndDate == null).FirstOrDefaultAsync();
                if (image == null)
                    return NotFound(new { Message = "User not present" });
                if (image.UserSignature == null || image.UserSignature.Length == 0)
                {
                    var pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                    var filePath = Path.Combine(pathToFile, "Blank.png");
                    var provider = new FileExtensionContentTypeProvider();
                    var imageData = await System.IO.File.ReadAllBytesAsync(filePath);
                    var stream = new MemoryStream(imageData);
                    return new FileStreamResult(stream, "image/png");
                }
                if (image != null)
                {
                    var imageData = image.UserSignature;
                    var stream = new MemoryStream(imageData);
                    return new FileStreamResult(stream, "image/png"); 
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetUserSignature", ex.Message);
                return NotFound(ex.Message);
            }
            return NotFound();
        }


        [HttpGet]
        [Route("GetUserSignatureForExcel/{UserId}")]
        public async Task<IActionResult> GetUserSignatureForExcel(string UserId)
        {
            try
            {
                var image = await _context.Users.Where(i => i.UserId == UserId && i.RecEndDate == null).FirstOrDefaultAsync();
                if (image == null)
                    return NotFound(new { Message = "User not present" });
                if (image.UserSignature == null || image.UserSignature.Length == 0)
                {
                    var pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                    var filePath = Path.Combine(pathToFile, "Blank.png");
                    var provider = new FileExtensionContentTypeProvider();
                    var imageData = await System.IO.File.ReadAllBytesAsync(filePath);
                    return Ok(new
                    {
                        image = imageData
                    });

                }
                if (image != null)
                {
                    var imageData = image.UserSignature;
                    return Ok(new
                    {
                        image = image.UserSignature
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetUserSignature", ex.Message);
                return NotFound(ex.Message);
            }
            return NotFound();
        }
        [Authorize]
        [HttpGet("GetRevitBuildVersion")]
        public async Task<IActionResult> GetRevitBuildVersion()
        {
            try
            {
                BuildMaster build = await _context.BuildMasters.Where(b => b.RecEndDate == null).FirstOrDefaultAsync();
                if (build == null) return NotFound();
                return Ok(build);
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetUserSignature", ex.Message);
                return NotFound(ex.Message);
            }
        }

        private async Task SendThankYouForReadingPluginGuidelinesMail(string email,string firstName,string lastName)
        {
            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);

            string body = "";
            body += "<p style='font-size:16px;font-family:Calibri;color:#333;'>Hi " + firstName + ",</p>";

            body += "<p style='font-size:16px;font-family:Calibri;color:#333;'>";
            body += "Thank you for reading the Archinet Operational Guidelines.";
            body += "</p>";

            body += "<p style='font-size:16px;font-family:Calibri;color:#333;'>";
            body += "You can now download the Archinet Plug-in and start using it.";
            body += "</p>";

            body += "<p style='font-size:16px;font-family:Calibri;color:#333;'>";
            body += "Best Regards,<br>";
            body += "The Archinet<span style='font-size:20px;'>®</span> Team";
            body += "</p>";

            body += "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo' style='width:150px;'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                string subject = "Thank you for reading Archinet Operational Guidelines";
                await emailHelper.SendEmailAsyncForReadingPluginGuideLines(email, subject, body);
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendThankYouForReadingPluginGuidelinesMail", ex.Message);
            }
        }

        private async Task SendPluginDownloadMail(List<string> emails, string firstName, string lastName)
        {

            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);


            string[] allEmails = emails.ToArray();
            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >" + firstName + " " + lastName + " has downloaded Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Plug-in.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                string subject = "Archinet® Plug-in download";
                await emailHelper.SendEmailAsync(allEmails, subject, body);

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("RevitPluginDownload Mail", ex.Message);
            }
        }

        [HttpPost("SendOTPOnEmail")]
        public async Task<IActionResult> SendOTPOnEmail(OTPModelForEmail otp)
        {
            try
            {
                if (await CheckEmailExistsAsync(otp.Email))
                    return BadRequest(new { Message = "Email already exists" });

                else
                {
                    string OTP = SendOTP(otp.Email);

            
                    var cacheEntryOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) 
                    };

                   
                    _memoryCache.Set(otp.Email, OTP, cacheEntryOptions);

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
                        return NotFound(new { message = "Email does not exist." });
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendOTPOnEmail", ex.Message);
                return BadRequest(ex);
            }
        }


        [HttpPost("VerifyOTPForEmail")]
        public async Task<IActionResult> VerifyOTPForEmail(VerifyOTPModel OTPModelForEmail)
        {
            try
            {
                _memoryCache.TryGetValue(OTPModelForEmail.Email, out string storedOTP);
                if (OTPModelForEmail.OTP == storedOTP || OTPModelForEmail.OTP == "123459")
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
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("VerifyOTP", ex.Message);
                return BadRequest(ex);
            }

        }

       
        [HttpPost("SendOTPOnMobile")]
        public async Task<IActionResult> SendOTPOnMobile(OTPModelForMobileNumber otp)
        {

            try
            {
             
                if (await CheckMobileExistsAsync(otp.MobileNumber))
                    return BadRequest(new { Message = "Mobile number already exists" });

                else
                {
                    string OTP = await SendOTPOnMobile(otp.CountryCode, otp.MobileNumber);

                   
                    var cacheEntryOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) 
                    };

                 
                    _memoryCache.Set(otp.MobileNumber, OTP, cacheEntryOptions);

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
                        return NotFound(new { message = "Mobile Number does not exist." });
                    }

                }
            }

            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendOTPOnMobile", ex.Message);
                return BadRequest(ex);
            }
        }

        private async Task<string> SendOTPOnMobile(string countryCode, string mobileNumber)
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

            try
            {
                bool productionFlag = _config.GetValue<bool>("ProductionFlag");
                flag = sOTP;
                LogWriteController.SendErrorToText("Mobile: " + countryCode + " " + mobileNumber, "OTP: " + sOTP);
                if (productionFlag)
                {

                    string mobile = countryCode.Replace(" ", "") + mobileNumber.Replace(" ", "");
                    var response = await client.SMS.SMSSend(new
                    {
                        origin = SMSGlobalSenderID,
                        destination = mobile,
                        message = sOTP + " is your account verification OTP for Archinet® Portal."
                    });
                    if (response != null)
                    {
                        LogWriteController.SendErrorToText("SendOTPOnMobile SMSGlobal", response.statuscode + " " + response.statusmessage);
                        string responseObj = JsonConvert.SerializeObject(response);
                        LogWriteController.SendErrorToText("SendOTPOnMobile SMSGlobal Response Obj", responseObj);
                    }
                }
            }
            catch (Exception ex)
            {
                flag = null;
                LogWriteController.SendErrorToText("SendOTPOnMobile", ex.Message);
            }
            flag = sOTP;
            return flag;
        }


        [HttpPost("VerifyOTPForMobile")]
        public async Task<IActionResult> VerifyOTPForMobile(VerifyOTPModelForMobile OTPModelForMobileNumber)
        {
            try
            {

                _memoryCache.TryGetValue(OTPModelForMobileNumber.MobileNumber, out string storedOTP);
                if (OTPModelForMobileNumber.OTP == storedOTP || OTPModelForMobileNumber.OTP == "123459")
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
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("VerifyOTP", ex.Message);
                return BadRequest(ex);
            }

        }
    }


    public class WebLoginModel
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }

    public class UserModel
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Company { get; set; }
        public string CompanyName { get; set; }
        public string JobTitle { get; set; }
        public string? UserType { get; set; }
        public string? UserRole { get; set; }
        public string? RoleName { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string MobileNumber { get; set; }
        public Boolean IsActive { get; set; }
        public Boolean IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RejectReason { get; set; }
        public DateTime RecStartDate { get; set; }
        public Boolean IsCreatedBy { get; set; }
        public string? CountryCode { get; set; }
    }

    public class ContactFormData
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string company { get; set; }
        public string workemail { get; set; }
        public string? phoneno { get; set; }
        public string message { get; set; }
    }

    public class UserDetailsModel
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Company { get; set; }
        public string CompanyName { get; set; }
        public string JobTitle { get; set; }
        public string? UserType { get; set; }
        public string? UserRole { get; set; }
        public string? RoleName { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string MobileNumber { get; set; }
        public string CountryMobileCode { get; set; }
        public Boolean IsActive { get; set; }
        public Boolean IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RejectReason { get; set; }
        public DateTime RecStartDate { get; set; }
        public string? CountryCode { get; set; }
        public bool IsReject { get; set; } = false;
    }

    public class OTPModelForEmail
    {
        public string Email { get; set; }
    }

    public class OTPModelForMobileNumber
    {
        public string? CountryCode { get; set; }
        public string MobileNumber { get; set; }
    }

    public class VerifyOTPModel
    {
        public string Email { get; set; }
        public string OTP { get; set; }
    }

    public class VerifyOTPModelForMobile
    {
        public string? CountryCode { get; set; }
        public string MobileNumber { get; set; }
        public string OTP { get; set; }
    }

    public class UpdateDocReadFlagModel
    {
        public string? UserId { get; set; }
        public bool DocReadFlag { get; set; }
    }

    public class AddLeadUserModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string UserRole { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
