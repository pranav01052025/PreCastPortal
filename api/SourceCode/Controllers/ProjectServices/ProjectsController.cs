using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using netDxf;
using netDxf.Entities;
using SourceCode.Controllers.AuthenticationServices;
using SourceCode.Controllers.SearchServices;
using SourceCode.Data;
using SourceCode.Helper;
using SourceCode.Models;
using SourceCode.Models.ActivityLogs;
using SourceCode.Models.DoorSchedule;
using SourceCode.Models.HardwareSet;
using SourceCode.Models.Log;
using SourceCode.Models.Notification;
using SourceCode.Models.Project;
using System.Security.Cryptography;


namespace SourceCode.Controllers.ProjectServices
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : Controller
    {
        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;
        public ProjectsController(SilverShoreDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TempModel>>> GetProjects()
        {
            LogWriteController.SendErrorToText("GetProject", "Test");
            var data = await (from project in _context.Projects
                              join user in _context.Users on project.LastUpdatedBy equals user.UserId
                              where project.RecEndDate == null && user.RecEndDate == null
                              select new TempModel
                              {
                                  Id = project.Id,
                                  ProjectId = project.ProjectId,
                                  ProjectName = project.ProjectName,
                                  ConstructionProject = project.ConstructionProject,
                                  ProjectDescription = project.ProjectDescription,
                                  ProjectStage = project.ProjectStage,
                                  ProjectStatus = project.ProjectStatus,
                                  CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                  City = project.City,
                                  GeographicalLocation = project.GeographicalLocation,
                                  Country = project.Country,
                                  BuildingType = project.BuildingType,
                                  ProjectRevision = project.ProjectRevision,
                                  CreatedDate = project.CreatedDate,
                                  LastUpdatedBy = user.FirstName + " " + user.LastName,
                                  ApprovalDate = project.ApprovalDate,
                                  Currency = project.Currency,
                                  IsArchived = project.IsArchived,
                                  IsApproved = project.IsApproved,
                                  ApprovedBy = project.ApprovedBy,
                                  RecStartDate = project.RecStartDate,
                                  RevitUpload = project.RevitUpload

                              }).ToListAsync();
            foreach (var item in data)
            {
                item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                //item.DoorScheduleFlag = await _context.DoorScheduleMasters.AnyAsync(c => c.ProjectID == item.ProjectId && c.RecEndDate == null);
                item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
            }
            return data;
        }

        [Authorize]
        [HttpGet("{ProjectId}")]
        public async Task<ActionResult<IEnumerable<TempModel>>> GetProjectByProjectId(string ProjectId)
        {
            var retailFlag = await _context.Projects
        .Where(p => p.ProjectId == ProjectId && p.RecEndDate == null)
        .Select(p => p.RetailFlag)
        .FirstOrDefaultAsync();

            var revitUpload = await _context.Projects
.Where(p => p.ProjectId == ProjectId && p.RecEndDate == null)
.Select(p => p.RevitUpload)
.FirstOrDefaultAsync();
            List<TempModel> data;
            if (retailFlag == false)
            {
                if (revitUpload == true)
                {
                    data = await (from project in _context.Projects
                                  join user in _context.Users on project.LastUpdatedBy equals user.UserId
                                  join company in _context.Companies on project.CompanyId equals company.CompanyId
                                  where project.RecEndDate == null && user.RecEndDate == null && project.ProjectId == ProjectId
                                  select new TempModel
                                  {
                                      Id = project.Id,
                                      ProjectId = project.ProjectId,
                                      ProjectName = project.ProjectName,
                                      ProjectDescription = project.ProjectDescription,
                                      ProjectStage = project.ProjectStage,
                                      ConstructionProject = project.ConstructionProject,
                                      ProjectStatus = project.ProjectStatus,
                                      CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                      City = project.City,
                                      GeographicalLocation = project.GeographicalLocation,
                                      Country = project.Country,
                                      BuildingType = project.BuildingType,
                                      ProjectRevision = project.ProjectRevision,
                                      CreatedDate = project.CreatedDate,
                                      LastUpdatedBy = user.FirstName + " " + user.LastName,
                                      ApprovalDate = project.ApprovalDate,
                                      RecStartDate = project.RecStartDate,
                                      Currency = project.Currency,
                                      IsArchived = project.IsArchived,
                                      IsApproved = project.IsApproved,
                                      RejectReason = project.Message,
                                      CompanyId = company.CompanyId,
                                      Company = company.CompanyName,
                                      CurrencyConversionRate = _context.Currencies.Where(c => c.CurrencyType == project.Currency).Select(c => c.ConversionRate).FirstOrDefault(),
                                      VATIncludeStatus = _context.Countries.Where(c => c.CountryName == project.Country).Select(c => c.VAT).FirstOrDefault() != 0 ? true : false,
                                      VAT = _context.Countries.Where(c => c.CountryName == project.Country).Select(c => c.VAT).FirstOrDefault(),
                                      MobileNumber = user.MobileNumber,
                                      Category = user.UserRole,
                                      ProjectValue = project.ProjectValue,
                                      UploadAccess = project.UserUploads,
                                      RetailFlag = project.RetailFlag,
                                      RevitUpload = project.RevitUpload
                                  }).ToListAsync();
                }
                else
                {
                    data = await (from project in _context.Projects
                                  join user in _context.CompanyContact on project.LastUpdatedBy equals user.CompanyContactID
                                  join company in _context.Companies on project.CompanyId equals company.CompanyId
                                  where project.RecEndDate == null && user.RecEndDate == null && project.ProjectId == ProjectId
                                  select new TempModel
                                  {
                                      Id = project.Id,
                                      ProjectId = project.ProjectId,
                                      ProjectName = project.ProjectName,
                                      ProjectDescription = project.ProjectDescription,
                                      ProjectStage = project.ProjectStage,
                                      ConstructionProject = project.ConstructionProject,
                                      ProjectStatus = project.ProjectStatus,
                                      CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                      City = project.City,
                                      GeographicalLocation = project.GeographicalLocation,
                                      Country = project.Country,
                                      BuildingType = project.BuildingType,
                                      ProjectRevision = project.ProjectRevision,
                                      CreatedDate = project.CreatedDate,
                                      LastUpdatedBy = user.ContactName,
                                      ApprovalDate = project.ApprovalDate,
                                      RecStartDate = project.RecStartDate,
                                      Currency = project.Currency,
                                      IsArchived = project.IsArchived,
                                      IsApproved = project.IsApproved,
                                      RejectReason = project.Message,
                                      CompanyId = company.CompanyId,
                                      Company = company.CompanyName,
                                      CurrencyConversionRate = _context.Currencies.Where(c => c.CurrencyType == project.Currency).Select(c => c.ConversionRate).FirstOrDefault(),
                                      VATIncludeStatus = _context.Countries.Where(c => c.CountryName == project.Country).Select(c => c.VAT).FirstOrDefault() != 0 ? true : false,
                                      VAT = _context.Countries.Where(c => c.CountryName == project.Country).Select(c => c.VAT).FirstOrDefault(),
                                      ProjectValue = project.ProjectValue,
                                      UploadAccess = project.UserUploads,
                                      RetailFlag = project.RetailFlag,
                                      RevitUpload = project.RevitUpload
                                  }).ToListAsync();
                }

                if (data.Count == 0)
                {
                    return NotFound();
                }
                foreach (var item in data)
                {
                    item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                  
                    item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
                }
                return data;
            }
            if (retailFlag == true)
            {
                var data1 = await (from project in _context.Projects
                                   join cc in _context.CompanyContact on project.LastUpdatedBy equals cc.CompanyContactID
                                   join company in _context.Companies on project.CompanyId equals company.CompanyId
                                   where project.RecEndDate == null && cc.RecEndDate == null && project.ProjectId == ProjectId
                                   select new TempModel
                                   {
                                       Id = project.Id,
                                       ProjectId = project.ProjectId,
                                       ConstructionProject = project.ConstructionProject,
                                       ProjectName = project.ProjectName,
                                       ProjectDescription = project.ProjectDescription,
                                       ProjectStage = project.ProjectStage,
                                       ProjectStatus = project.ProjectStatus,
                                       CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                       City = project.City,
                                       GeographicalLocation = project.GeographicalLocation,
                                       Country = project.Country,
                                       BuildingType = project.BuildingType,
                                       ProjectRevision = project.ProjectRevision,
                                       CreatedDate = project.CreatedDate,
                                       LastUpdatedBy = cc.ContactName,
                                       ApprovalDate = project.ApprovalDate,
                                       RecStartDate = project.RecStartDate,
                                       Currency = project.Currency,
                                       IsArchived = project.IsArchived,
                                       IsApproved = project.IsApproved,
                                       RejectReason = project.Message,
                                       CompanyId = company.CompanyId,
                                       Company = company.CompanyName,
                                       CurrencyConversionRate = _context.Currencies.Where(c => c.CurrencyType == project.Currency).Select(c => c.ConversionRate).FirstOrDefault(),
                                       VATIncludeStatus = _context.Countries.Where(c => c.CountryName == project.Country).Select(c => c.VAT).FirstOrDefault() != 0 ? true : false,
                                       VAT = _context.Countries.Where(c => c.CountryName == project.Country).Select(c => c.VAT).FirstOrDefault(),
                                       ProjectValue = project.ProjectValue,
                                       UploadAccess = project.UserUploads,
                                       RetailFlag = project.RetailFlag,
                                       RevitUpload = project.RevitUpload
                                   }).ToListAsync();

                if (data1.Count == 0)
                {
                    return NotFound();
                }
                foreach (var item in data1)
                {
                    item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                  
                    item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
                }
                return data1;
            }
            else
            {
                return BadRequest("Something went wrong");
            }
        }


        [Authorize]
        [HttpGet("GetProjectsByUser/{UserId}")]
        public async Task<ActionResult<IEnumerable<TempModel>>> GetProjectsByUser(string UserId, bool Flag = false)
        {
            var user = await _context.Users.Where(s => s.UserId == UserId && s.RecEndDate == null).FirstAsync();
            var data = new List<TempModel>();
            if (user.UserRole == "Admin" || user.UserRole == "Lead")
            {
                data = await (from project in _context.Projects
                              where project.RecEndDate == null && project.IsArchived != true && project.RetailFlag == false
                              select new TempModel
                              {
                                  ProjectId = project.ProjectId,
                                  ProjectName = project.ProjectName,
                                  ProjectDescription = project.ProjectDescription,
                                  ProjectStage = project.ProjectStage,
                                  ProjectStatus = project.ProjectStatus,
                                  CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                  City = project.City,
                                  GeographicalLocation = project.GeographicalLocation,
                                  Country = project.Country,
                                  BuildingType = project.BuildingType,
                                  ProjectRevision = project.ProjectRevision,
                                  CreatedDate = project.CreatedDate,
                                  LastModifiedDate = project.LastModifiedDate,
                                  ApprovalDate = project.ApprovalDate,
                                  RecStartDate = project.RecStartDate,
                                  IsArchived = project.IsArchived,
                                  IsApproved = project.IsApproved,
                                  Currency = project.Currency,
                                  RetailFlag = project.RetailFlag,
                                  RevitUpload = project.RevitUpload
                              }).Distinct().ToListAsync();

                if (data.Count == 0)
                {
                    return NotFound();
                }
                foreach (var item in data)
                {
                    item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                    
                    item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
                }
            }
            else
            {
                data = await (from MapUser in _context.ProjectUserMappings
                              join project in _context.Projects on MapUser.ProjectId equals project.ProjectId
                              join user1 in _context.Users on MapUser.ExternalUserId equals user1.UserId
                              where project.RecEndDate == null && user1.RecEndDate == null && user1.UserId == UserId && MapUser.ExternalUserId == UserId && project.IsArchived != true && project.RetailFlag == false && project.RevitUpload == true
                              select new TempModel
                              {
                                  ProjectId = project.ProjectId,
                                  ProjectName = project.ProjectName,
                                  ProjectDescription = project.ProjectDescription,
                                  ProjectStage = project.ProjectStage,
                                  ProjectStatus = project.ProjectStatus,
                                  CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                  City = project.City,
                                  GeographicalLocation = project.GeographicalLocation,
                                  Country = project.Country,
                                  BuildingType = project.BuildingType,
                                  ProjectRevision = project.ProjectRevision,
                                  CreatedDate = project.CreatedDate,
                                  LastModifiedDate = project.LastModifiedDate,
                                  ApprovalDate = project.ApprovalDate,
                                  RecStartDate = project.RecStartDate,
                                  IsArchived = project.IsArchived,
                                  IsApproved = project.IsApproved,
                                  Currency = project.Currency,
                                  RetailFlag = project.RetailFlag,
                                  RevitUpload = project.RevitUpload
                              }).Distinct().ToListAsync();

                if (user.UserRole == "User")
                {
                    var data1 = (from assignUser in _context.ProjectUserAssignments
                                 join project in _context.Projects on assignUser.ProjectId equals project.ProjectId
                                 join user1 in _context.Users on project.LastUpdatedBy equals user1.UserId
                                 where project.RecEndDate == null && user1.RecEndDate == null && assignUser.RecEndDate == null && assignUser.InternalUserId == UserId && project.IsArchived != true && project.RetailFlag == false
                                 select new TempModel
                                 {
                                     ProjectId = project.ProjectId,
                                     ProjectName = project.ProjectName,
                                     ProjectDescription = project.ProjectDescription,
                                     ProjectStage = project.ProjectStage,
                                     ProjectStatus = project.ProjectStatus,
                                     CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                     City = project.City,
                                     GeographicalLocation = project.GeographicalLocation,
                                     Country = project.Country,
                                     BuildingType = project.BuildingType,
                                     ProjectRevision = project.ProjectRevision,
                                     CreatedDate = project.CreatedDate,
                                     LastModifiedDate = project.LastModifiedDate,
                                     ApprovalDate = project.ApprovalDate,
                                     RecStartDate = project.RecStartDate,
                                     IsArchived = project.IsArchived,
                                     IsApproved = project.IsApproved,
                                     Currency = project.Currency,
                                     RetailFlag = project.RetailFlag,
                                     RevitUpload = project.RevitUpload
                                 }).Distinct().ToList();
                    if (data1 != null && data1.Count > 0)
                    {
                        data = data.Union(data1).Distinct().ToList();
                    }
                }
                if (data.Count == 0)
                {
                    return NotFound();
                }
                foreach (var item in data)
                {
                    item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                   
                    item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
                }
            }
            if (Flag == true)
            {
                return data.OrderByDescending(s => s.LastModifiedDate).Take(4).ToList();
            }
            return data.OrderByDescending(s => s.LastModifiedDate).ToList();
        }


        [Authorize]
        [HttpPost("CreateProject")]
        public async Task<IActionResult> CreateProject(ProjectObjFromUIModel projectObj)
        {
            try
            {
                if (projectObj == null)
                    return BadRequest("Invalid project data");

                if (await CheckProjectNameExistsAsync(projectObj.ProjectName))
                    return BadRequest(new { Message = "Project Name already exists" });

                byte[] imageData = null;
                var imageRootPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Images");

                string fileName;

                if (projectObj.RetailFlag)
                {
                    fileName = "ss_logo.jpg";
                }
                else
                {
                    fileName = await _context.BuildingTypes
                        .Where(b => b.Type == projectObj.BuildingType)
                        .Select(b => b.FilePath)
                        .FirstOrDefaultAsync()
                        ?? "ss_logo.jpg";
                }

                var fullImagePath = Path.Combine(imageRootPath, fileName);

                if (System.IO.File.Exists(fullImagePath))
                {
                    imageData = await System.IO.File.ReadAllBytesAsync(fullImagePath);
                }

                long count = await _context.Projects.CountAsync();
                string projectId = "P" + (count + 1).ToString().PadLeft(5, '0');

                Project project = new Project();
                project.Id = Guid.NewGuid();
                project.ProjectId = projectId;
                project.ProjectName = projectObj.ProjectName;
                project.ProjectDescription = projectObj.ProjectDescription;
                project.Country = projectObj.Country;
                project.City = projectObj.City;
                project.CustomerReferenceNumber = projectObj.CustomerReferenceNumber;
                project.RetailFlag = projectObj.RetailFlag;
                project.ProjectStage = projectObj.RetailFlag ? "N/A" : projectObj.ProjectStage;
                project.BuildingType = projectObj.RetailFlag ? "N/A" : projectObj.BuildingType;
                project.LastUpdatedBy = projectObj.LastUpdatedBy;
                project.UserUploads = projectObj.LastUpdatedBy;
                project.RecBy = projectObj.RecBy;
                project.CreatedDate = DateTime.Now;
                project.RecStartDate = DateTime.Now;
                project.LastModifiedDate = DateTime.Now;
                project.IsArchived = false;
                project.IsApproved = projectObj.RetailFlag;
                project.ProjectRevision = 1;
                project.ProjectStatus = "Under Execution";
                project.LogStatus = false;
                project.ProjectImage = imageData;
                project.RevitUpload = projectObj.RevitUpload;

                if (projectObj.RetailFlag == false)
                {
                    if (projectObj.RevitUpload == true)
                    {
                        project.CompanyId = (
                            from c in _context.Companies
                            join u in _context.Users on c.CompanyName equals u.Company
                            where u.UserId == project.LastUpdatedBy
                                  && u.RecEndDate == null
                                  && c.RecEndDate == null
                            select c.CompanyId
                        ).FirstOrDefault();
                    }
                    else
                    {
                        project.CompanyId = (
                                                //from u in _context.Users
                                                from cc in _context.CompanyContact
                                                    //on u.UserId equals cc.UserId
                                                join c in _context.Companies
                                                    on cc.CompanyID equals c.CompanyId
                                                where cc.CompanyContactID == project.LastUpdatedBy
                                                      //&& u.RecEndDate == null
                                                      && cc.RecEndDate == null
                                                      && c.RecEndDate == null
                                                select c.CompanyId
                                            ).FirstOrDefault();
                    }
                }
                if (projectObj.RetailFlag == true)
                {
                    project.Currency = "DHS";
                    project.CompanyId = (
                        //from u in _context.Users
                        from cc in _context.CompanyContact
                            //on u.UserId equals cc.UserId
                        join c in _context.Companies
                            on cc.CompanyID equals c.CompanyId
                        where cc.CompanyContactID == project.LastUpdatedBy
                              //&& u.RecEndDate == null
                              && cc.RecEndDate == null
                              && c.RecEndDate == null
                        select c.CompanyId
                    ).FirstOrDefault();
                }


                await _context.Projects.AddAsync(project);
                await _context.SaveChangesAsync();

                ProjectAuthorization project1 = new ProjectAuthorization();
                project1.Id = new Guid();
                project1.ProjectId = project.ProjectId;
                project1.RequestDate = project.CreatedDate;
                project1.AuthorizationStatus = "Pending";
                if (projectObj.RetailFlag == false)
                {
                    project1.ApproveFlag = false;
                }
                else
                {
                    project1.ApproveFlag = true;
                }
                project1.RecStartDate = DateTime.Now;
                project1.RecBy = project.RecBy;
                await _context.ProjectAuthorizations.AddAsync(project1);
                await _context.SaveChangesAsync();



                ProjectUserMapping projectUser = new ProjectUserMapping();
                projectUser.Id = new Guid();
                projectUser.ProjectId = project.ProjectId;
                projectUser.ExternalUserId = project.LastUpdatedBy;
                projectUser.AssignDate = DateTime.Now;
                projectUser.RecStartDate = DateTime.Now;
                projectUser.IsProjectOwner = true;
                projectUser.RecEndDate = null;
                projectUser.RecBy = project.RecBy;
                await _context.ProjectUserMappings.AddAsync(projectUser);
                await _context.SaveChangesAsync();

                var user = await _context.Users.Where(u => u.UserId == project.RecBy && u.RecEndDate == null).FirstAsync();
                ActivityLog activityLog = new ActivityLog();
                activityLog.Id = new Guid();
                activityLog.EntityId = project.ProjectId;
                activityLog.EntityType = "Project";
                activityLog.Activity = user.FirstName + " " + user.LastName + " created the project.";
                activityLog.CreatedOn = DateTime.Now;
                await _context.ActivityLogs.AddAsync(activityLog);
                await _context.SaveChangesAsync();

                LogMaster logMaster = new LogMaster();
                logMaster.Id = new Guid();
                logMaster.LogMessage = "New Project " + project.ProjectName + " is created" + " by " + user.FirstName + " " + user.LastName + "."; ;
                logMaster.ProjectId = "-";
                logMaster.ScheduleRevision = 0;
                logMaster.CreatedDate = DateTime.Now;
                logMaster.CreatedBy = project.LastUpdatedBy;
                logMaster.RecEndDate = null;
                await _context.LogMaster.AddAsync(logMaster);
                await _context.SaveChangesAsync();


                if (projectObj.RetailFlag == false)
                {
                    NotificationModel model = new NotificationModel();
                    model.Message = "New Project " + project.ProjectName + " is created" + " by " + user.FirstName + " " + user.LastName + "."; ;
                    model.NotificationType = "Action";
                    model.ReceiverId = "2";
                    model.ParentNotificationId = 0;
                    model.SenderId = project.LastUpdatedBy;
                    model.ProjectModule = project.ProjectId;
                    model.ReceiverMail = new List<string>();
                    NotificationService notificationService = new NotificationService(_config["APIBaseURL"]);
                    notificationService.SendNotification(model);
                }

                List<string> LeadMailList = GetLeadMailList();
                List<string> AdminMailList = GetAdminMailList();
                List<string> combinedMailList = LeadMailList.Concat(AdminMailList).ToList();
                if (projectObj.RetailFlag == false)
                {
                    Task.Run(() => SendCreateProjectMail(combinedMailList, project.ProjectName, user.FirstName, user.LastName));
                }


                return Ok(new
                {
                    StatusCode = 200,
                    ProjectId = project.ProjectId,
                    Message = "Project Created Successfully!!"
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CreateProject", ex.ToString());
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("ActivityLogsByProject/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<ActivityLog>>> ActivityLogsByProject(string ProjectId)
        {
            var data = await _context.ActivityLogs.Where(s => s.EntityId == ProjectId).OrderByDescending(s => s.CreatedOn).Take(3).ToListAsync();
            while (data.Count < 3)
            {
                data.Add(new ActivityLog
                {
                    Activity = "-",
                    CreatedOn = null,
                    EntityId = "-",
                    EntityType = "-",
                    Id = new Guid()
                });
            }
            return data;
        }

        private async Task SendCreateProjectMail(List<string> emails, string projectName, string firstName, string lastName)
        {
            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);

            string[] allEmails = emails.ToArray();
            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >This is to let you know that a new project " + projectName + " has been created by " + firstName + " " + lastName + ".</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                await emailHelper.SendEmailAsync(allEmails, "New Project Creation", body);

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CreateProject Mail", ex.Message);
            }
        }


        [HttpGet]
        [Route("GetConstructionProjectName")]
        public async Task<IActionResult> GetConstructionProjectName()
        {
            try
            {
                var constructionProjectList = await _context.Projects
                    .Where(p =>
                        p.RecEndDate == null &&
                        !string.IsNullOrEmpty(p.ConstructionProject))
                    .Select(p => p.ConstructionProject)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToListAsync();

                return Ok(constructionProjectList);
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetConstructionProjectName", ex.ToString());
                return BadRequest("Failed to load construction project names");
            }
        }


        [HttpGet]
        [Route("GetProjectImage/{ProjectId}")]
        public async Task<IActionResult> GetImage(string ProjectId)
        {
            try
            {
                string path = Path.Combine(@"C:\ArchinetData", "Files");
                path = Path.Combine(path, "ProjectImages");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                List<string> files = Directory.GetFiles(path).ToList();
                if (files.Any(d => d.Contains(ProjectId)))
                {
                    string imagePath = files.FirstOrDefault(d => d.Contains(ProjectId));
                    if (string.IsNullOrEmpty(imagePath))
                        return BadRequest(new { Message = "Image not present" });
                    byte[] bytes = await System.IO.File.ReadAllBytesAsync(imagePath);
                    string eTag = Convert.ToBase64String(MD5.Create().ComputeHash(bytes));
                    Response.Headers.Append("ETag", eTag);

                    if (Request.Headers["If-None-Match"] == eTag)
                    {
                        return StatusCode(304); // Not Modified
                    }
                    MemoryStream stream = new MemoryStream(bytes);
                    return new FileStreamResult(stream, "image/jpeg"); // Adjust content type if needed
                }
                else
                {
                    var image = await _context.Projects.Where(i => i.ProjectId == ProjectId && i.RecEndDate == null).FirstAsync();
                    if (image == null)
                    {
                        return NotFound(new { Message = "Project Not Present" });
                    }
                    if (image.ProjectImage == null)
                    {
                        return BadRequest(new { Message = "Image not present" });
                    }
                    if (image != null)
                    {
                        var imageData = image.ProjectImage;
                        var stream = new MemoryStream(imageData);
                        string eTag = Convert.ToBase64String(MD5.Create().ComputeHash(imageData));
                        Response.Headers.Append("ETag", eTag);

                        if (Request.Headers["If-None-Match"] == eTag)
                        {
                            return StatusCode(304); // Not Modified
                        }
                        return new FileStreamResult(stream, "image/jpeg"); // Adjust content type if needed
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetProjectImage", ex.Message);
            }
            return NotFound();
        }

        [HttpGet("GeoLocationList")]
        public async Task<ActionResult<IEnumerable<string>>> GeoLocationList()
        {
            var data = await _context.GeographicalLocations.Where(d => d.RecEndDate == null).Select(s => s.Location).OrderBy(s => s).ToListAsync();
            return data;
        }

        [HttpGet("CountryList/{Location}")]
        public async Task<ActionResult<IEnumerable<string>>> CountryList(string Location)
        {
            var data = await _context.Countries.Where(s => s.Continent.Contains(Location) && s.RecEndDate == null).Select(s => s.CountryName).OrderBy(s => s).ToListAsync();
            return data;
        }

        [HttpGet("AllCountriesList")]
        public async Task<ActionResult> AllCountriesList()
        {
            var data = await _context.Countries.Where(s => s.RecEndDate == null).OrderBy(s => s.CountryName).ToListAsync();
            return Ok(data);
        }

        [HttpGet("CityList/{Country}")]
        public async Task<ActionResult<IEnumerable<string>>> CityList(string Country = "-")
        {
            List<string> data = new List<string>();
            try
            {
                if (Country == "-")
                {
                    data = await _context.Cities.Where(s => s.RecEndDate == null).Select(s => s.CityName).OrderBy(s => s).ToListAsync();
                }
                else
                {
                    data = await _context.Cities.Where(s => s.Country.Contains(Country) && s.RecEndDate == null).Select(s => s.CityName).OrderBy(s => s).ToListAsync();
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CityList", ex.Message);
            }
            return data;
        }

        [HttpGet("GetCountryCode/{Country}")]
        public async Task<ActionResult<IEnumerable<string>>> GetCountryCode(string Country)
        {
            var countryCode = await _context.Countries
         .Where(s => s.CountryName.Contains(Country))
         .Select(s => s.CountryMobileCode)
         .FirstOrDefaultAsync();

            return Ok(countryCode);

        }

        [Authorize]
        [HttpGet("BuildingTypeList")]
        public async Task<ActionResult<IEnumerable<string>>> BuildingTypeList()
        {
            List<string> buildingType = new List<string>();
            try
            {
                buildingType = await _context.BuildingTypes.Where(d => d.RecEndDate == null).Select(s => s.Type).OrderBy(s => s).ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("BuildingTypeList", ex.Message);
            }
            return buildingType;
        }

        [Authorize]
        [HttpGet("CurrencyList")]
        public async Task<ActionResult<IEnumerable<string>>> CurrencyList()
        {
            List<string> currencyList = new List<string>();
            try
            {
                currencyList = await _context.Currencies.Where(d => d.RecEndDate == null).Select(s => s.CurrencyType).OrderBy(s => s).ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("currencyList", ex.Message);
            }
            return currencyList;
        }

        [Authorize]
        [HttpGet("ProjectStageList")]
        public async Task<ActionResult<IEnumerable<string>>> ProjectStageList()
        {
            List<string> projectStage = new List<string>();
            try
            {
                projectStage = await _context.ProjectStages.Where(d => d.RecEndDate == null).OrderBy(d => d.Id).Select(s => s.Stage).ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ProjectStageList", ex.Message);
            }
            return projectStage;
        }

        [Authorize]
        [HttpGet("ProjectStatusList")]
        public async Task<ActionResult<IEnumerable<string>>> ProjectStatusList()
        {
            List<string> projectStatus = new List<string>();
            try
            {
                projectStatus = await _context.ProjectStatusMasters.Where(d => d.RecEndDate == null).Select(s => s.ProjectStatus).ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ProjectStatusList", ex.Message);
            }
            return projectStatus;
        }

        [Authorize]
        [HttpGet("ProjectStatusListForRetail")]
        public async Task<ActionResult<IEnumerable<string>>> ProjectStatusListForRetail()
        {
            List<string> projectStatus = new List<string>();
            try
            {
                projectStatus = await _context.ProjectStatusMasters.Where(d => d.RecEndDate == null && d.RetailFlag == true).Select(s => s.ProjectStatus).ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ProjectStatusList", ex.Message);
            }
            return projectStatus;
        }

        [Authorize]
        [HttpGet("GetInternalUsers")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetInternalUsers()
        {
            var data = await (from u in _context.Users
                              where (u.UserRole == "Admin" || u.UserRole == "Lead" || u.UserRole == "User") && u.IsApproved == true && u.RecEndDate == null
                              select new InternalUserModel
                              {
                                  UserId = u.UserId,
                                  Name = u.FirstName + " " + u.LastName,
                              }).OrderBy(s => s.Name).ToListAsync();
            return data;
        }

        [Authorize]
        [HttpGet("GetAssignedUsers/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetAssignedUsers(string ProjectId)
        {

            var data = await (from up in _context.ProjectUserAssignments
                              join u in _context.Users on up.InternalUserId equals u.UserId
                              where u.RecEndDate == null && up.RecEndDate == null && up.ProjectId == ProjectId
                              select new InternalUserModel
                              {
                                  UserId = up.InternalUserId,
                                  Name = u.FirstName + " " + u.LastName,
                              }).OrderBy(s => s.Name).ToListAsync();
            return data;
        }


        [Authorize]
        [HttpPost("UpdateProjectByUser")]
        public async Task<IActionResult> UpdateProjectByUser(UpdateProjectByUserModel projectObj)
        {

            if (await CheckProjectNameExistsAsync(projectObj.ProjectName, projectObj.ProjectId))
                return BadRequest(new { Message = "Project Name already exists" });

            if (projectObj == null)
                return BadRequest();
            var data1 = await _context.Projects.Where(s => s.ProjectId == projectObj.ProjectId && s.RecEndDate == null).FirstOrDefaultAsync();
            if (data1 == null)
                return BadRequest();
            data1.RecEndDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception Ex)
            {
                Console.WriteLine("UpdateProjectByUser" + Ex.Message);
                LogWriteController.SendErrorToText("UpdateProjectByUser", Ex.Message);
            }

            Project objUserRegister = data1;
            objUserRegister.Id = Guid.NewGuid();
            objUserRegister.ProjectName = projectObj.ProjectName;
            objUserRegister.ProjectDescription = projectObj.ProjectDescription;
            objUserRegister.ProjectStage = projectObj.ProjectStage;
            objUserRegister.City = projectObj.City;
            objUserRegister.GeographicalLocation = projectObj.GeographicalLocation;
            objUserRegister.Country = projectObj.Country;
            objUserRegister.BuildingType = projectObj.BuildingType;
            objUserRegister.CustomerReferenceNumber = projectObj.CustomerReferenceNumber;
            objUserRegister.RecBy = projectObj.RecBy;
            objUserRegister.RecStartDate = DateTime.Now;
            objUserRegister.RecEndDate = null;
            objUserRegister.ProjectRevision = objUserRegister.ProjectRevision + 1;
            objUserRegister.LastModifiedDate = DateTime.Now;

            await _context.Projects.AddAsync(objUserRegister);
            await _context.SaveChangesAsync();

            var user = await _context.Users.Where(u => u.UserId == objUserRegister.RecBy && u.RecEndDate == null).FirstAsync();
            if (user != null)
            {
                ActivityLog activityLog = new ActivityLog();
                activityLog.Id = new Guid();
                activityLog.EntityId = objUserRegister.ProjectId;
                activityLog.EntityType = "Project";
                activityLog.Activity = user.FirstName + " " + user.LastName + " updated the project.";
                activityLog.CreatedOn = DateTime.Now;
                await _context.ActivityLogs.AddAsync(activityLog);
                await _context.SaveChangesAsync();
            }
            return Ok(new
            {
                StatusCode = 200,
                ProjectId = objUserRegister.ProjectId,
                Message = "Project Updated Successfully!!"
            });
        }

      
        [Authorize]
        [HttpPost("UpdateProject")]
        public async Task<IActionResult> UpdateProject(UpdateProjectModel projectObj)
        {
            var flag = false;
            if (projectObj == null)
                return BadRequest();

            if (await CheckProjectNameExistsAsync(projectObj.ProjectName, projectObj.ProjectId))
                return BadRequest(new { Message = "Project Name already exists" });

            var data1 = await _context.Projects.Where(s => s.ProjectId == projectObj.ProjectId && s.RecEndDate == null
            ).FirstOrDefaultAsync();
            if (data1 == null)
                return BadRequest();
            data1.RecEndDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception Ex)
            {
                LogWriteController.SendErrorToText("UpdateProject", Ex.Message);
            }

            Project objUserRegister = data1;
            // notification
            var user1 = await _context.Users.Where(u => u.UserId == projectObj.ApprovedBy && u.RecEndDate == null).FirstAsync();
            if (user1 != null)
            {
                if (data1.IsApproved == false && projectObj.IsApproved == true)
                {
                    try
                    {
                        NotificationModel model = new NotificationModel();
                        model.Message = "Project " + objUserRegister.ProjectName + " is approved by " + user1.FirstName + " " + user1.LastName + ".";
                        model.NotificationType = "Action";
                        model.ReceiverId = objUserRegister.LastUpdatedBy;
                        model.ParentNotificationId = 0;
                        model.SenderId = projectObj.ApprovedBy;
                        model.ProjectModule = objUserRegister.ProjectId;
                        model.ReceiverMail = new List<string>();
                        NotificationService notificationService = new NotificationService(_config["APIBaseURL"]);
                        notificationService.SendNotification(model);

                        LogMaster logMaster = new LogMaster();
                        logMaster.Id = new Guid();
                        logMaster.LogMessage = "Project " + objUserRegister.ProjectName + " is approved by " + user1.FirstName + " " + user1.LastName + ".";
                        logMaster.ProjectId = "-";
                        logMaster.ScheduleRevision = 0;
                        logMaster.CreatedDate = DateTime.Now;
                        logMaster.CreatedBy = projectObj.ApprovedBy;
                        logMaster.RecEndDate = null;
                        await _context.LogMaster.AddAsync(logMaster);
                        await _context.SaveChangesAsync();

                        var email = (from u in _context.Users
                                     where u.UserId == objUserRegister.LastUpdatedBy && u.RecEndDate == null
                                     select u.Email).FirstOrDefault();

                        Task.Run(() => SendApprovalMail(email, objUserRegister.ProjectName));
                    }
                    catch (Exception ex)
                    {
                        LogWriteController.SendErrorToText("UpdateProject", ex.Message);
                    }
                    flag = true;
                }

                if (data1.ProjectStatus != projectObj.ProjectStatus)
                {
                    if (projectObj.ProjectStatus == "Win" || projectObj.ProjectStatus == "Lost")
                    {
                        try
                        {
                            NotificationModel model = new NotificationModel();
                            model.Message = "Project Status of Project " + objUserRegister.ProjectName + " has been set to " +
                            projectObj.ProjectStatus + " by " + user1.FirstName + " " + user1.LastName + ".";
                            model.NotificationType = "Action";
                            model.ReceiverId = "2";
                            model.ParentNotificationId = 0;
                            model.SenderId = projectObj.RecBy;
                            model.ProjectModule = objUserRegister.ProjectId;
                            model.ReceiverMail = new List<string>();
                            NotificationService notificationService = new NotificationService(_config["APIBaseURL"]);
                            notificationService.SendNotification(model);
                        }
                        catch (Exception ex)
                        {
                            LogWriteController.SendErrorToText("UpdateProject", ex.Message);

                        }
                    }

                }
            }

            objUserRegister.Id = Guid.NewGuid();
            objUserRegister.ProjectName = projectObj.ProjectName;
            objUserRegister.ConstructionProject = projectObj.ConstructionProject;
            objUserRegister.ProjectDescription = projectObj.ProjectDescription;
            objUserRegister.ProjectStatus = projectObj.ProjectStatus;
            objUserRegister.City = projectObj.City;
            objUserRegister.GeographicalLocation = projectObj.GeographicalLocation;
            objUserRegister.Country = projectObj.Country;
            objUserRegister.CustomerReferenceNumber = projectObj.CustomerReferenceNumber;
            objUserRegister.IsArchived = projectObj.IsArchived;
            objUserRegister.RetailFlag = projectObj.RetailFlag;
            objUserRegister.Currency = projectObj.Currency;
            objUserRegister.UserUploads = string.Join(",", projectObj.UploadAccessUsers);
            objUserRegister.RecBy = projectObj.RecBy;
            objUserRegister.RecStartDate = DateTime.Now;
            objUserRegister.RetailFlag = projectObj.RetailFlag;
            if (!projectObj.RetailFlag)
            {
                objUserRegister.ProjectStage = projectObj.ProjectStage;
                objUserRegister.BuildingType = projectObj.BuildingType;
            }
            else
            {
                objUserRegister.ProjectStage = data1.ProjectStage;
                objUserRegister.BuildingType = data1.BuildingType;
            }

            if (projectObj.IsApproved)
            {
                objUserRegister.RecEndDate = null;
            }
            else
            {
                objUserRegister.RecEndDate = DateTime.Now;
            }
            objUserRegister.ProjectRevision = objUserRegister.ProjectRevision + 1;
            objUserRegister.IsApproved = projectObj.IsApproved;
            objUserRegister.ApprovedBy = projectObj.ApprovedBy;
            if (objUserRegister.ApprovalDate == null)
            {
                objUserRegister.ApprovalDate = projectObj.ApprovalDate;
            }
            objUserRegister.Message = projectObj.Message;
            objUserRegister.LastModifiedDate = DateTime.Now;

            await _context.Projects.AddAsync(objUserRegister);
            await _context.SaveChangesAsync();

            if (objUserRegister.IsApproved)
            {
                var data2 = await _context.ProjectAuthorizations.Where(p => p.ProjectId == projectObj.ProjectId && p.RecEndDate == null).FirstOrDefaultAsync();
                if (data2 != null)
                {
                    if (data2.ApproveFlag != objUserRegister.IsApproved)
                    {
                        data2.RecEndDate = DateTime.Now;
                        try
                        {
                            await _context.SaveChangesAsync();
                        }
                        catch (Exception Ex)
                        {
                            Console.WriteLine("UpdateProjectAuthorization" + Ex.Message);
                            LogWriteController.SendErrorToText("UpdateProjectAuthorization", Ex.Message);
                        }
                        ProjectAuthorization projectAuthorization = data2;
                        projectAuthorization.Id = new Guid();
                        projectAuthorization.AuthorizationStatus = "Approved";
                        projectAuthorization.ApproveFlag = objUserRegister.IsApproved;
                        projectAuthorization.AuthorizationDate = projectObj.ApprovalDate;
                        projectAuthorization.AuthorizationReason = projectObj.Message;
                        projectAuthorization.AuthorizedBy = projectObj.ApprovedBy;
                        projectAuthorization.RecStartDate = DateTime.Now;
                        projectAuthorization.RecEndDate = null;
                        projectAuthorization.RecBy = objUserRegister.RecBy;
                        await _context.ProjectAuthorizations.AddAsync(projectAuthorization);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            else
            {
                var data2 = await _context.ProjectAuthorizations.Where(p => p.ProjectId == projectObj.ProjectId && p.RecEndDate == null).FirstOrDefaultAsync();
                if (data2 != null)
                {
                    if (data2.ApproveFlag != objUserRegister.IsApproved)
                    {
                        data2.RecEndDate = DateTime.Now;
                        try
                        {
                            await _context.SaveChangesAsync();
                        }
                        catch (Exception Ex)
                        {
                            LogWriteController.SendErrorToText("UpdateProjectAuthorization", Ex.Message);
                        }
                        ProjectAuthorization projectAuthorization = data2;
                        projectAuthorization.Id = new Guid();
                        projectAuthorization.AuthorizationStatus = "Rejected";
                        projectAuthorization.ApproveFlag = objUserRegister.IsApproved;
                        projectAuthorization.AuthorizationDate = projectObj.ApprovalDate;
                        projectAuthorization.AuthorizationReason = projectObj.Message;
                        projectAuthorization.AuthorizedBy = projectObj.ApprovedBy;
                        projectAuthorization.RecStartDate = DateTime.Now;
                        projectAuthorization.RecEndDate = null;
                        projectAuthorization.RecBy = objUserRegister.RecBy;
                        await _context.ProjectAuthorizations.AddAsync(projectAuthorization);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            await SaveUserAssignments(projectObj.ProjectId, projectObj.RecBy, projectObj.AssignedUsers);
            await SaveUserMappings(projectObj.ProjectId, projectObj.RecBy, projectObj.MappingUsers);

            var user = await _context.Users.Where(u => u.UserId == objUserRegister.RecBy && u.RecEndDate == null).FirstAsync();
            if (user != null)
            {
                ActivityLog activityLog = new ActivityLog();
                activityLog.Id = new Guid();
                activityLog.EntityId = objUserRegister.ProjectId;
                activityLog.EntityType = "Project";
                if (flag)
                {
                    activityLog.Activity = user.FirstName + " " + user.LastName + " approved the project.";
                }
                else
                {
                    activityLog.Activity = user.FirstName + " " + user.LastName + " updated the project.";
                }
                activityLog.CreatedOn = DateTime.Now;
                await _context.ActivityLogs.AddAsync(activityLog);
                await _context.SaveChangesAsync();
            }
            return Ok(new
            {
                StatusCode = 200,
                ProjectId = objUserRegister.ProjectId,
                Message = "Project Updated Successfully!!"
            });
        }


        private async Task SaveUserAssignments(string ProjectId, string RecBy, string assignedUsers = "-")
        {
            if (string.IsNullOrEmpty(assignedUsers))
                assignedUsers = "";
            char[] separator = { ',' };
            string[] Users = assignedUsers.Split(separator);
            var data = await _context.ProjectUserAssignments.Where(p => p.ProjectId == ProjectId && p.RecEndDate == null).Select(s => s.InternalUserId).ToListAsync();
            var data1 = new List<string>();
            var data2 = new List<string>();
            if (data.Count > 0)
            {
                data1 = Users.Except(data).ToList();
                data2 = data.Except(Users).ToList();
            }
            else
            {
                data1 = Users.ToList();
            }
            if (data1.Count() > 0)
            {
                foreach (var item in data1)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        ProjectUserAssignment projectUser = new ProjectUserAssignment();
                        projectUser.Id = new Guid();
                        projectUser.ProjectId = ProjectId;
                        projectUser.InternalUserId = item.Trim().ToString();
                        projectUser.AssignDate = DateTime.Now;
                        projectUser.RecStartDate = DateTime.Now;
                        projectUser.RecEndDate = null;
                        projectUser.RecBy = RecBy;
                        await _context.ProjectUserAssignments.AddAsync(projectUser);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            if (data2.Count() > 0)
            {
                foreach (var item in data2)
                {
                    var data3 = await _context.ProjectUserAssignments.Where(s => s.ProjectId == ProjectId && s.InternalUserId == item && s.RecEndDate == null).FirstOrDefaultAsync();
                    data3.RecEndDate = DateTime.Now;
                    try
                    {
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception Ex)
                    {
                        Console.WriteLine("SaveUserAssignments" + Ex.Message);
                        LogWriteController.SendErrorToText("SaveUserAssignments", Ex.Message);
                    }
                }
            }
        }

        private async Task SendApprovalMail(string email, string projectName)
        {
            string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
            string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
            byte[] imageBytes = System.IO.File.ReadAllBytes(file);
            string base64Image = Convert.ToBase64String(imageBytes);

            string body = "<p style = 'font-size:16px; font-family:Calibri; color:#333;' > Hi there,</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >We're excited to let you know that your project " + projectName + " has been approved. You can now proceed with the next steps.</p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Should you have any questions or need assistance, feel free to reach out to us at<br><a href='mailto:support@archinet.ae' style='color:#333;'>support@archinet.ae</a>. </p>";
            body = body + "<p style = 'font-size:16px; font-family:Calibri; color:#333;' >Best Regards,<br>The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team</p>";
            body = body + "<img src='data:image/png;base64," + base64Image + "' alt='Archinet Logo'/>";

            try
            {
                EmailHelper emailHelper = new EmailHelper();
                await emailHelper.SendEmailAsync(new string[] { email }, "Project Approval", body, true);

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ApproveProject Mail", ex.Message);
            }
        }

       
        private async Task SaveUserMappings(string ProjectId, string RecBy, string MappedUsers = "-")
        {
            if (string.IsNullOrEmpty(MappedUsers))
                MappedUsers = "";
            char[] separator = { ',' };
            string[] Users = MappedUsers.Split(separator);
            var data = await _context.ProjectUserMappings.Where(p => p.ProjectId == ProjectId && p.IsProjectOwner == false && p.RecEndDate == null).Select(s => s.ExternalUserId).ToListAsync();
            var data1 = new List<string>();
            var data2 = new List<string>();
            if (data.Count > 0)
            {
                data1 = Users.Except(data).ToList();
                data2 = data.Except(Users).ToList();
            }
            else
            {
                data1 = Users.ToList();
                data1.RemoveAll(d => string.IsNullOrWhiteSpace(d));
            }
            if (data1.Count() > 0)
            {
                foreach (var item in data1)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        ProjectUserMapping projectUser = new ProjectUserMapping();
                        projectUser.Id = new Guid();
                        projectUser.ProjectId = ProjectId;
                        projectUser.ExternalUserId = item.Trim().ToString();
                        projectUser.AssignDate = DateTime.Now;
                        projectUser.RecStartDate = DateTime.Now;
                        projectUser.IsProjectOwner = false;
                        projectUser.RecEndDate = null;
                        projectUser.RecBy = RecBy;
                        await _context.ProjectUserMappings.AddAsync(projectUser);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            if (data2.Count() > 0)
            {
                foreach (var item in data2)
                {
                    var data3 = await _context.ProjectUserMappings.Where(s => s.ProjectId == ProjectId && s.ExternalUserId == item && s.IsProjectOwner == false && s.RecEndDate == null).FirstOrDefaultAsync();
                    data3.RecEndDate = DateTime.Now;
                    try
                    {
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception Ex)
                    {
                        Console.WriteLine("SaveUserMappings" + Ex.Message);
                        LogWriteController.SendErrorToText("SaveUserMappings", Ex.Message);
                    }
                }
            }
        }


        [Authorize]
        [HttpGet("GetArchivedProjectsByUser/{UserId}")]  
        public async Task<ActionResult<IEnumerable<TempModel>>> GetArchivedProjectsByUser(string UserId)
        {
            var user = await _context.Users.Where(s => s.UserId == UserId && s.RecEndDate == null).FirstAsync();
            if (user == null)
            {
                return NotFound();
            }
            var data = new List<TempModel>();
            if (user.UserRole == "Admin" || user.UserRole == "Lead")
            {
                data = await (from project in _context.Projects
                                 
                              where project.RecEndDate == null && project.IsArchived == true
                              select new TempModel
                              {
                                  Id = project.Id,
                                  ProjectId = project.ProjectId,
                                  ProjectName = project.ProjectName,
                                  ProjectDescription = project.ProjectDescription,
                                  ProjectStage = project.ProjectStage,
                                  ProjectStatus = project.ProjectStatus,
                                  CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                  City = project.City,
                                  GeographicalLocation = project.GeographicalLocation,
                                  Country = project.Country,
                                  BuildingType = project.BuildingType,
                                  ProjectRevision = project.ProjectRevision,
                                  CreatedDate = project.CreatedDate,
                                  LastUpdatedBy = user.FirstName + " " + user.LastName,
                                  ApprovalDate = project.ApprovalDate,
                                  RecStartDate = project.RecStartDate,
                                  IsArchived = project.IsArchived,
                                  IsApproved = project.IsApproved,
                              }).ToListAsync();
                if (data.Count == 0)
                {
                    return NotFound();
                }
                foreach (var item in data)
                {
                    item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                  
                    item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
                }
            }
            else
            {
                data = await (from project in _context.Projects
                              join user1 in _context.Users on project.LastUpdatedBy equals user1.UserId
                              where project.RecEndDate == null && user1.RecEndDate == null && user1.UserId == UserId && project.IsArchived == true
                              select new TempModel
                              {
                                  Id = project.Id,
                                  ProjectId = project.ProjectId,
                                  ProjectName = project.ProjectName,
                                  ProjectDescription = project.ProjectDescription,
                                  ProjectStage = project.ProjectStage,
                                  ProjectStatus = project.ProjectStatus,
                                  CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                  City = project.City,
                                  GeographicalLocation = project.GeographicalLocation,
                                  Country = project.Country,
                                  BuildingType = project.BuildingType,
                                  ProjectRevision = project.ProjectRevision,
                                  CreatedDate = project.CreatedDate,
                                  LastUpdatedBy = user.FirstName + " " + user.LastName,
                                  ApprovalDate = project.ApprovalDate,
                                  RecStartDate = project.RecStartDate,
                                  IsArchived = project.IsArchived,
                                  IsApproved = project.IsApproved,
                              }).ToListAsync();
                if (user.UserRole == "User")
                {
                    var data1 = (from assignUser in _context.ProjectUserAssignments
                                 join project in _context.Projects on assignUser.ProjectId equals project.ProjectId
                                 join user1 in _context.Users on project.LastUpdatedBy equals user1.UserId
                                 where project.RecEndDate == null && user1.RecEndDate == null && assignUser.RecEndDate == null && assignUser.InternalUserId == UserId && project.IsArchived == true
                                 select new TempModel
                                 {
                                     Id = project.Id,
                                     ProjectId = project.ProjectId,
                                     ProjectName = project.ProjectName,
                                     ProjectDescription = project.ProjectDescription,
                                     ProjectStage = project.ProjectStage,
                                     ProjectStatus = project.ProjectStatus,
                                     CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                     City = project.City,
                                     GeographicalLocation = project.GeographicalLocation,
                                     Country = project.Country,
                                     BuildingType = project.BuildingType,
                                     ProjectRevision = project.ProjectRevision,
                                     CreatedDate = project.CreatedDate,
                                     LastUpdatedBy = user1.FirstName + " " + user1.LastName,
                                     ApprovalDate = project.ApprovalDate,
                                     RecStartDate = project.RecStartDate,
                                     IsArchived = project.IsArchived,
                                     IsApproved = project.IsApproved,
                                     Currency = project.Currency
                                 }).ToList();
                    if (data1 != null && data1.Count > 0)
                    {
                        data = data.Union(data1).Distinct().ToList();
                    }
                }
                if (data.Count == 0)
                {
                    return NotFound();
                }
                foreach (var item in data)
                {
                    item.Revisions = GetTotalRevisions(item.ProjectId).Result;
                    //item.DoorScheduleFlag = await _context.DoorScheduleMasters.AnyAsync(c => c.ProjectID == item.ProjectId && c.RecEndDate == null);
                    item.ProjectHierarchyFlag = await _context.ProjectHierarchyMasters.AnyAsync(c => c.ParentId == item.ProjectId && c.RecEndDate == null);
                }
            }
            return data;
        }

        [Authorize]
        [HttpGet("NotApprovedProjectList")]
        public async Task<ActionResult<IEnumerable<ProjectModel>>> NotApprovedProject()
        {
            var data = (from p in _context.Projects
                        join c in _context.Companies on p.CompanyId equals c.CompanyId
                        join u in _context.Users on p.LastUpdatedBy equals u.UserId
                        where p.IsApproved == false
                              && p.RecEndDate == null
                              && c.RecEndDate == null
                              && u.RecEndDate == null
                        select new ProjectModel
                        {
                            ProjectId = p.ProjectId,
                            ProjectName = p.ProjectName,
                            ProjectDescription = p.ProjectDescription,
                            ProjectStage = p.ProjectStage,
                            ProjectStatus = p.ProjectStatus,
                            CustomerReferenceNumber = string.IsNullOrEmpty(p.CustomerReferenceNumber) ? "NA" : p.CustomerReferenceNumber,
                            City = p.City,
                            GeographicalLocation = p.GeographicalLocation,
                            Country = p.Country,
                            BuildingType = p.BuildingType,
                            ProjectRevision = p.ProjectRevision,
                            CreatedDate = p.CreatedDate,
                            LastUpdatedBy = p.LastUpdatedBy,
                            CompanyId = p.CompanyId,
                            UserName = u.FirstName + " " + u.LastName,
                            CompanyName = c.CompanyName,
                            ApprovalDate = p.ApprovalDate,
                            IsApproved = p.IsApproved,
                            IsArchived = p.IsArchived,
                            Currency = p.Currency,
                            ApprovedBy = p.ApprovedBy,
                            RejectReason = p.Message,
                            UploadAccessUsers = p.UserUploads,
                            RetailFlag = p.RetailFlag,
                            RevitUpload = p.RevitUpload
                        }).ToList();

            var data1 = (from p in _context.Projects
                         join c in _context.Companies on p.CompanyId equals c.CompanyId
                         join cc in _context.CompanyContact on p.LastUpdatedBy equals cc.CompanyContactID
                         where p.IsApproved == false
                               && p.RecEndDate == null
                               && c.RecEndDate == null
                               && cc.RecEndDate == null
                         select new ProjectModel
                         {
                             ProjectId = p.ProjectId,
                             ProjectName = p.ProjectName,
                             ProjectDescription = p.ProjectDescription,
                             ProjectStage = p.ProjectStage,
                             ProjectStatus = p.ProjectStatus,
                             CustomerReferenceNumber = string.IsNullOrEmpty(p.CustomerReferenceNumber) ? "NA" : p.CustomerReferenceNumber,
                             City = p.City,
                             GeographicalLocation = p.GeographicalLocation,
                             Country = p.Country,
                             BuildingType = p.BuildingType,
                             ProjectRevision = p.ProjectRevision,
                             CreatedDate = p.CreatedDate,
                             LastUpdatedBy = p.LastUpdatedBy,
                             CompanyId = p.CompanyId,
                             UserName = cc.ContactName,
                             CompanyName = c.CompanyName,
                             ApprovalDate = p.ApprovalDate,
                             IsApproved = p.IsApproved,
                             IsArchived = p.IsArchived,
                             Currency = p.Currency,
                             ApprovedBy = p.ApprovedBy,
                             RejectReason = p.Message,
                             UploadAccessUsers = p.UserUploads,
                             RetailFlag = p.RetailFlag,
                             RevitUpload = p.RevitUpload
                         }).ToList();

            var finalData = data1.Union(data).ToList();

            return finalData;
        }


        [Authorize]
        [HttpGet("GetApprovedProjectList")]
        public async Task<ActionResult<IEnumerable<ProjectModel>>> GetApprovedProjectList()
        {
            var data = (from p in _context.Projects
                        join c in _context.Companies on p.CompanyId equals c.CompanyId
                        join u in _context.Users on p.LastUpdatedBy equals u.UserId
                        where p.IsApproved == true && p.RecEndDate == null && c.RecEndDate == null && u.RecEndDate == null
                        select new ProjectModel
                        {
                            ProjectId = p.ProjectId,
                            ProjectName = p.ProjectName,
                            ProjectDescription = p.ProjectDescription,
                            ProjectStage = p.ProjectStage,
                            ProjectStatus = p.ProjectStatus,
                            CustomerReferenceNumber = string.IsNullOrEmpty(p.CustomerReferenceNumber) ? "NA" : p.CustomerReferenceNumber,
                            City = p.City,
                            GeographicalLocation = p.GeographicalLocation,
                            Country = p.Country,
                            BuildingType = p.BuildingType,
                            ProjectRevision = p.ProjectRevision,
                            CreatedDate = p.CreatedDate,
                            LastUpdatedBy = p.LastUpdatedBy,
                            CompanyId = p.CompanyId,
                            UserName = u.FirstName + " " + u.LastName,
                            CompanyName = c.CompanyName,
                            ApprovalDate = p.ApprovalDate,
                            IsApproved = p.IsApproved,
                            IsArchived = p.IsArchived,
                            Currency = p.Currency,
                            ApprovedBy = p.ApprovedBy,
                            RejectReason = p.Message
                        }).ToList();
            return data;
        }

       
        private async Task<bool> CheckProjectNameExistsAsync(string ProjectName, string ProjectId = "-")
        {
            if (ProjectId == "-")
            {
                return await _context.Projects.AnyAsync(x => x.ProjectName.ToLower() == ProjectName.ToLower() && x.RecEndDate == null);
            }
            else
            {
                return await _context.Projects.AnyAsync(x => x.ProjectName.ToLower() == ProjectName.ToLower() && x.ProjectId != ProjectId && x.RecEndDate == null);
            }
        }

        private async Task<int> GetTotalRevisions(string ProjectId)
        {
            var data = await _context.Projects.Where(r => r.RecEndDate == null && r.ProjectId == ProjectId).CountAsync();
            return data;
        }

        [Authorize]
        [HttpGet("GetProjectStatus/{ProjectId}")]
        public async Task<ActionResult<ProjectStatusModel>> GetProjectStatus(string ProjectId)
        {
            Project ProjectData = await _context.Projects.Where(p => p.ProjectId == ProjectId && p.RecEndDate == null).FirstOrDefaultAsync();
            bool ProjectApproval = false;
            string uploadAccess = "";
            if (ProjectData != null)
            {
                ProjectApproval = ProjectData.IsApproved;
                uploadAccess = string.IsNullOrEmpty(ProjectData.UserUploads) ? "" : ProjectData.UserUploads;
            }
           

            ProjectStatusModel projectStatus = new ProjectStatusModel();
            projectStatus.ProjectApproval = ProjectApproval;
           
            projectStatus.UploadAccessUsers = uploadAccess;
            return projectStatus;
        }

      
        private List<string> GetLeadMailList()
        {
            var data = _context.Users.Where(r => r.UserRole == "Lead" && r.RecEndDate == null).Select(r => r.Email).ToList();

            return data;
        }
        private List<string> GetAdminMailList()
        {
            var data = _context.Users.Where(r => r.UserRole == "Admin" && r.RecEndDate == null).Select(r => r.Email).ToList();

            return data;
        }

        [Authorize]
        [HttpGet("GetProjectLogStatus/{ProjectId}")]
        public async Task<ProjectLogStatusModel> GetProjectLogStatus(string ProjectId)
        {
            bool LogStatus = await _context.Projects.Where(p => p.ProjectId == ProjectId && p.RecEndDate == null).Select(p => p.LogStatus).FirstAsync();
            return new ProjectLogStatusModel()
            {
                LogStatus = LogStatus
            };
        }

        [Authorize]
        [HttpPost("SetProjectLogStatus")]
        public async Task<IActionResult> SetProjectLogStatus(SetProjectLogStatusModel Project)
        {
            var ProjectData = await _context.Projects.Where(p => p.ProjectId == Project.ProjectId && p.RecEndDate == null).FirstAsync();
            ProjectData.LogStatus = true;
            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Project Log enabled"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                LogWriteController.SendErrorToText("SetProjectLogStatus", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetCompanySpecificUserList/{ProjectId}")]
        public async Task<ActionResult> GetCompanySpecificUserList(string ProjectId)
        {
            var project = await _context.Projects
                .Where(p => p.ProjectId == ProjectId && p.RecEndDate == null)
                .Select(p => new { p.RetailFlag, p.RevitUpload })
                .FirstOrDefaultAsync();

            if (project == null)
                return NotFound("Project not found");

            if (project.RetailFlag == false)
            {
                try
                {
                    if (project.RevitUpload)
                    {
                        var data = (from c in _context.Companies
                                    join p in _context.Projects on c.CompanyId equals p.CompanyId
                                    join u in _context.Users on c.CompanyName equals u.Company
                                    where p.ProjectId == ProjectId
                                          && u.RecEndDate == null
                                          && p.RecEndDate == null
                                          && c.RecEndDate == null
                                    select u)
                                    .OrderBy(u => u.FirstName)
                                    .ToList();

                        return Ok(data);
                    }
                    else
                    {
                        var data = (from c in _context.Companies
                                    join p in _context.Projects on c.CompanyId equals p.CompanyId
                                    join u in _context.CompanyContact on c.CompanyId equals u.CompanyID
                                    where p.ProjectId == ProjectId
                                          && u.RecEndDate == null
                                          && p.RecEndDate == null
                                          && c.RecEndDate == null
                                    select u)
                                    .OrderBy(u => u.ContactName)
                                    .ToList();

                        return Ok(data);
                    }
                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("GetCompanySpecificUserList", ex.Message);

                    return StatusCode(StatusCodes.Status400BadRequest,
                        "Something went wrong while getting Company Specific User list");
                }
            }

            return BadRequest("Project is not retail");
        }

        [HttpGet("GetCompanySpecificUserListForRetail/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<string>>> GetCompanySpecificUserListForRetail(string ProjectId)
        {
            var retailFlag = await _context.Projects
                .Where(p => p.ProjectId == ProjectId && p.RecEndDate == null)
                .Select(p => p.RetailFlag)
                .FirstOrDefaultAsync();

            if (retailFlag == null)
                return NotFound("Project not found");

            if (retailFlag == true)
            {
                var data = (from project in _context.Projects
                            join cc in _context.CompanyContact on project.CompanyId equals cc.CompanyID
                            where project.ProjectId == ProjectId && project.RecEndDate == null && cc.RecEndDate == null
                            select cc).OrderBy(name => name.ContactName).ToList();

                return Ok(data);
            }

            return BadRequest("Project is not retail");
        }


        
        [Authorize]
        [HttpGet("GetProjectHierarchy/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<ProjectHierarchyModel>>> GetProjectHierarchy(string ProjectId)
        {
            try
            {
                var data = (from ph in _context.ProjectHierarchyMasters
                            join p in _context.Projects on ph.ChildId equals p.ProjectId
                            join u in _context.Users on p.LastUpdatedBy equals u.UserId
                            where ph.ParentId == ProjectId && ph.RecEndDate == null & p.RecEndDate == null && u.RecEndDate == null
                            select new ProjectHierarchyModel
                            {
                                ParentId = ph.ParentId,
                                ProjectId = p.ProjectId,
                                ProjectName = p.ProjectName,
                                ProjectDescription = p.ProjectDescription,
                                ProjectStage = p.ProjectStage,
                                BuildingType = p.BuildingType,
                                Country = p.Country,
                                City = p.City,
                                CreatedDate = ph.CreatedDate,
                                LastUpdatedBy = p.LastUpdatedBy,
                                ProjectOwner = u.FirstName + " " + u.LastName,
                                Company = u.Company
                            }).OrderByDescending(p => p.CreatedDate).ToList();

                return data;
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetProjectHierarchy", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetCompanyByUserId/{UserId}")]
        public async Task<ActionResult<IEnumerable<CompanyListModel>>> GetCompanyByUserId(string UserId)
        {
            List<CompanyListModel> CompanyList = new List<CompanyListModel>();

            try
            {
                if (UserId.StartsWith('I'))
                {
                    CompanyList = (from c in _context.Companies
                                   where c.RecEndDate == null
                                   select new CompanyListModel
                                   {
                                       CompanyId = c.CompanyId,
                                       CompanyName = c.CompanyName
                                   }).OrderBy(c => c.CompanyName).ToList();
                }
                else if (UserId.StartsWith('E'))
                {
                    Users user = await _context.Users.Where(c => c.UserId == UserId && c.RecEndDate == null).FirstOrDefaultAsync();
                    CompanyList = (from c in _context.Companies
                                   where c.RecEndDate == null && c.CompanyName == user.Company
                                   select new CompanyListModel
                                   {
                                       CompanyId = c.CompanyId,
                                       CompanyName = c.CompanyName
                                   }).OrderBy(c => c.CompanyName).ToList();
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetCompanyByUserId", ex.Message);
            }
            return CompanyList;
        }

       
        [Authorize]
        [HttpGet("GetCompanyWiseUsers/{CompanyId}")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetCompanyWiseUsers(string CompanyId)
        {
            List<InternalUserModel> CompanyUsers = new List<InternalUserModel>();

            string CompanyName = await _context.Companies.Where(c => c.CompanyId == CompanyId && c.RecEndDate == null).Select(c => c.CompanyName).FirstAsync();

            CompanyUsers = (from u in _context.Users
                            where u.Company == CompanyName && u.IsApproved == true && u.RecEndDate == null
                            select new InternalUserModel
                            {
                                UserId = u.UserId,
                                Name = u.FirstName + " " + u.LastName
                            }).OrderBy(s => s.Name).ToList();

            return CompanyUsers;
        }

      
        [Authorize]
        [HttpGet("GetCompanyWiseUsersForRetail/{CompanyId}")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetCompanyWiseUsersForRetail(string CompanyId)
        {
            List<InternalUserModel> CompanyUsers = new List<InternalUserModel>();


            CompanyUsers = (from u in _context.CompanyContact
                            where u.CompanyID == CompanyId && u.RecEndDate == null
                            select new InternalUserModel
                            {
                                UserId = u.CompanyContactID,
                                Name = u.ContactName
                            }).OrderBy(s => s.Name).ToList();
            return CompanyUsers;
        }

        [Authorize]
        [HttpGet("GetUserListForMappingUsers/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetUserListForMappingUsers(string ProjectId)
        {
            try
            {
                var data = (from c in _context.Companies
                            join p in _context.Projects on c.CompanyId equals p.CompanyId
                            join u in _context.Users on c.CompanyName equals u.Company
                            where p.ProjectId == ProjectId && p.LastUpdatedBy != u.UserId && u.RecEndDate == null && p.RecEndDate == null && c.RecEndDate == null
                            select new InternalUserModel
                            {
                                UserId = u.UserId,
                                Name = u.FirstName + " " + u.LastName
                            }).OrderBy(s => s.Name).ToList();

                //       var companyName = await _context.Companies
                //.Where(c => c.CompanyId == Com)
                //.Select(c => c.CompanyName)
                //.FirstOrDefaultAsync();

                var data1 = (from c in _context.Companies
                             join p in _context.Projects on c.CompanyId equals p.CompanyId
                             join u in _context.CompanyContact on c.CompanyId equals u.CompanyID
                             where p.ProjectId == ProjectId && p.LastUpdatedBy != u.CompanyContactID && u.RecEndDate == null && p.RecEndDate == null && c.RecEndDate == null
                             select new InternalUserModel
                             {
                                 UserId = u.CompanyContactID,
                                 Name = u.ContactName
                             }).OrderBy(s => s.Name).ToList();
                data = data.Union(data1).Distinct().ToList();

                return data;
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetUserListForMappingUsers", ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [Authorize]
        [HttpGet("GetMappingUsers/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetMappingUsers(string ProjectId)
        {
            try
            {
                var data = (from up in _context.ProjectUserMappings
                            join u in _context.Users on up.ExternalUserId equals u.UserId
                            where u.RecEndDate == null && up.RecEndDate == null && up.ProjectId == ProjectId && up.IsProjectOwner == false
                            select new InternalUserModel
                            {
                                UserId = up.ExternalUserId,
                                Name = u.FirstName + " " + u.LastName,
                            }).OrderBy(s => s.Name).ToList();

                var data1 = (from up in _context.ProjectUserMappings
                             join u in _context.CompanyContact on up.ExternalUserId equals u.CompanyContactID
                             where u.RecEndDate == null && up.RecEndDate == null && up.ProjectId == ProjectId && up.IsProjectOwner == false
                             select new InternalUserModel
                             {
                                 UserId = up.ExternalUserId,
                                 Name = u.ContactName,
                             }).OrderBy(s => s.Name).ToList();

                data = data.Union(data1).Distinct().ToList();

                return data;
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetUserListForMappingUsers", ex.Message);
                return StatusCode(500, "Internal server error");

            }
        }
        [Authorize]
        [HttpGet("GetUploadAccessUsers/{ProjectId}")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetUploadAccessUsers(string ProjectId)
        {

            var project = await _context.Projects
                .Where(p => p.ProjectId == ProjectId && p.RecEndDate == null)
                .Select(p => p.UserUploads)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(project))
                return new List<InternalUserModel>();


            var userIds = project.Split(',')
                                 .Select(id => id.Trim())
                                 .Where(id => !string.IsNullOrEmpty(id))
                                 .ToList();


            var users = await _context.Users
                .Where(u => userIds.Contains(u.UserId) && u.RecEndDate == null)
                .Select(u => new InternalUserModel
                {
                    UserId = u.UserId,
                    Name = u.FirstName + " " + u.LastName
                })
                .OrderBy(u => u.Name)
                .ToListAsync();

            return users;
        }


        [HttpPost("GetUsersBasedOnRevitFlag")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetUsersBasedOnRevitFlag([FromBody] UserFilterDto model)
        {
            if (model.RevitUpload == false)
            {
                List<InternalUserModel> CompanyUsers = new List<InternalUserModel>();

                CompanyUsers = (from u in _context.CompanyContact
                                where u.CompanyID == model.CompanyId && u.RecEndDate == null
                                select new InternalUserModel
                                {
                                    UserId = u.CompanyContactID,
                                    Name = u.ContactName
                                }).OrderBy(s => s.Name).ToList();
                return CompanyUsers;
            }
            else
            {
                List<InternalUserModel> CompanyUsers = new List<InternalUserModel>();
                string CompanyName = await _context.Companies.Where(c => c.CompanyId == model.CompanyId && c.RecEndDate == null).Select(c => c.CompanyName).FirstAsync();

                CompanyUsers = (from u in _context.Users
                                where u.Company == CompanyName && u.IsApproved == true && u.RecEndDate == null
                                select new InternalUserModel
                                {
                                    UserId = u.UserId,
                                    Name = u.FirstName + " " + u.LastName
                                }).OrderBy(s => s.Name).ToList();
                return CompanyUsers;
            }
        }
    }

    public class UserFilterDto
    {
        public string CompanyId { get; set; }
        public bool RevitUpload { get; set; }
    }


  
    public class ProjectStatusModel
    {
        public bool ProjectApproval { get; set; }
        public bool CategoryMappingStatus { get; set; }
        public bool DoorScheduleStatus { get; set; }
        public string UploadAccessUsers { get; set; }
    }

    public class CompanyUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
    public class ProjectModel
    {
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectStage { get; set; }
        public string ProjectStatus { get; set; }
        public string GeographicalLocation { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string BuildingType { get; set; }
        public byte[]? ProjectImage { get; set; }
        public string? CustomerReferenceNumber { get; set; }
        public int ProjectRevision { get; set; }
        public DateTime CreatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public string CompanyId { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsApproved { get; set; }
        public string? Currency { get; set; }
        public string? Price { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RejectReason { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string UserName { get; set; }
        public string CompanyName { get; set; }
        public string? UploadAccessUsers { get; set; }
        public bool RetailFlag { get; set; }
        public bool RevitUpload { get; set; } = true;
    }

    public class TempModel
    {
        public Guid Id { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string? ConstructionProject { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectStage { get; set; }
        public string ProjectStatus { get; set; }
        public string GeographicalLocation { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string BuildingType { get; set; }
        public byte[]? ProjectImage { get; set; }
        public string? CustomerReferenceNumber { get; set; }
        public int ProjectRevision { get; set; }
        public DateTime CreatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsApproved { get; set; }
        public string? Currency { get; set; }
        public string? Price { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RejectReason { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
        public string? CompanyId { get; set; }
        public string? Company { get; set; }
        public int Revisions { get; set; }
        public bool VATIncludeStatus { get; set; }
        public double VAT { get; set; }
        public double? CurrencyConversionRate { get; set; }
        public string? MobileNumber { get; set; }
        public string? Category { get; set; }
        public bool? DoorScheduleFlag { get; set; }
        public bool? ProjectHierarchyFlag { get; set; }
        public double ProjectValue { get; set; } = 0;
        public string? UploadAccess { get; set; }
        public bool RetailFlag { get; set; }
        public bool RevitUpload { get; set; } = true;
    }

    public class InternalUserModel
    {
        public string UserId { get; set; }
        public string Name { get; set; }
    }

    public class ProjectLogStatusModel
    {
        public bool LogStatus { get; set; }
    }
    public class SetProjectLogStatusModel
    {
        public string ProjectId { get; set; }
    }

    public class ProjectHierarchyModel
    {
        public string ParentId { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectStage { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string BuildingType { get; set; }
        public DateTime CreatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public string ProjectOwner { get; set; }
        public string Company { get; set; }

    }

    public class ProjectScheduleModel
    {
        public string ProjectId { get; set; }
        public int ScheduleRevision { get; set; }
    }

}