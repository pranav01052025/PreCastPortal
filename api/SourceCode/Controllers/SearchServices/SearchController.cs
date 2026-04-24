using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SourceCode.Controllers.ProjectServices;
using SourceCode.Data;
using SourceCode.Models.Project;
using System.Globalization;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SourceCode.Controllers.SearchServices
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : Controller
    {
        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;
        public SearchController(SilverShoreDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        [Authorize]
        [HttpGet("GetCompanyList")]
        public async Task<ActionResult<IEnumerable<CompanyListModel>>> GetCompanyList()
        {
            List<CompanyListModel> CompanyList = new List<CompanyListModel>();
            CompanyList = (from c in _context.Companies
                           where c.RecEndDate == null
                           select new CompanyListModel
                           {
                               CompanyId = c.CompanyId,
                               CompanyName = c.CompanyName
                           }).OrderBy(c => c.CompanyName).ToList();
            return CompanyList;
        }

        [Authorize]
        [HttpGet("GetCityList")]
        public async Task<ActionResult<IEnumerable<CityListModel>>> GetCityList()
        {
            List<CityListModel> CityList = new List<CityListModel>();
            CityList = (from c in _context.Cities
                        where c.RecEndDate == null
                        select new CityListModel
                        {
                            CityName = c.CityName
                        }).OrderBy(c => c.CityName).ToList();
            return CityList;
        }

        [Authorize]
        [HttpGet("GetUserList")]
        public async Task<ActionResult<IEnumerable<InternalUserModel>>> GetUserList()
        {
            List<InternalUserModel> UserList = new List<InternalUserModel>();
            UserList = (from c in _context.Users
                        where c.RecEndDate == null && c.IsApproved == true
                        select new InternalUserModel
                        {
                            UserId = c.UserId,
                            Name = c.FirstName + " " + c.LastName
                        }).OrderBy(c => c.Name).ToList();
            return UserList;
        }
        [Authorize]
        [HttpGet("GetProjectList/{UserId}")]
        public async Task<ActionResult<IEnumerable<ProjectListModel>>> GetProjectList(string UserId)
        {
            List<ProjectListModel> Projects = new List<ProjectListModel>();
            var user = await _context.Users.Where(s => s.UserId == UserId && s.RecEndDate == null).FirstAsync();

            if (user.UserRole != "Admin" && user.UserRole != "Lead")
            {
                List<ProjectListModel> data = new List<ProjectListModel>();
                data = (from p in _context.Projects
                        join pu in _context.ProjectUserMappings on p.ProjectId equals pu.ProjectId
                        where pu.ExternalUserId == UserId && pu.RecEndDate == null && p.RecEndDate == null
                        select new ProjectListModel
                        {
                            ProjectId = p.ProjectId,
                            ProjectName = p.ProjectName,
                            RevitUpload = p.RevitUpload
                        }).Distinct().ToList();

                if (user.UserRole == "User")
                {
                    List<ProjectListModel> data1 = new List<ProjectListModel>();
                    data1 = (from p in _context.Projects
                             join pu in _context.ProjectUserAssignments on p.ProjectId equals pu.ProjectId
                             where pu.InternalUserId == UserId && pu.RecEndDate == null && p.RecEndDate == null
                             select new ProjectListModel
                             {
                                 ProjectId = p.ProjectId,
                                 ProjectName = p.ProjectName,
                                 RevitUpload = p.RevitUpload
                             }).Distinct().ToList();

                    if (data1 != null && data1.Count > 0)
                    {
                        data = data.Union(data1).Distinct().ToList();
                    }
                }
                Projects = data.Distinct().OrderBy(s => s.ProjectName).ToList();
            }
            else
            {
                Projects = (from c in _context.Projects
                            where c.RecEndDate == null
                            select new ProjectListModel
                            {
                                ProjectId = c.ProjectId,
                                ProjectName = c.ProjectName
                            }).OrderBy(p => p.ProjectName).ToList();
            }
            return Projects;
        }

        [HttpGet("GetArcConstructionProjectList")]
        public async Task<ActionResult<IEnumerable<string>>> GetConstructionProjectList()
        {
            try
            {
                var projectList = await _context.Projects
                    .Where(p => p.RecEndDate == null
                                && p.RetailFlag == false
                                && p.ConstructionProject != null)
                    .Select(p => p.ConstructionProject)
                    .Distinct()
                    .OrderBy(p => p)
                    .ToListAsync();

                if (projectList.Count > 0)
                {
                    return Ok(projectList);
                }
                else
                {
                    return Ok(new List<string>());
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetConstructionProjectList", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest,
                    "Something went wrong while getting Construction Project list");
            }
        }


        [Authorize]
        [HttpPost("GetProjectsFilter")]
        public async Task<ActionResult<ProjectFilterResponseModel>> GetProjectsFilter(ProjectsFilterRequestModel model)
        {
            ProjectFilterResponseModel response = new ProjectFilterResponseModel();
            try
            {
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (model.FromDate != "-")
                {
                    fromDate = getDate(model.FromDate).Date;
                }
                if (model.ToDate != "-")
                {
                    toDate = getDate(model.ToDate).Date;
                }
                List<Project> Projects = new List<Project>();

                Projects = await _context.Projects.Where(p => p.RecEndDate == null).Distinct().ToListAsync();
                if (model.ProjectNo != "-")
                {
                    Projects = Projects.Where(p => p.ProjectId.ToLower().Contains(model.ProjectNo.ToLower())).Distinct().ToList();
                }
                if (model.ProjectId != "-")
                {
                    Projects = Projects.Where(p => p.ProjectName.ToLower().Contains(model.ProjectId.ToLower())).Distinct().ToList();
                }
                if (model.CompanyId != "-")
                {
                    Projects = Projects.Where(p => p.CompanyId == model.CompanyId).Distinct().ToList();
                }

                if (model.BuildingType != "-")
                {
                    Projects = Projects.Where(p => p.BuildingType == model.BuildingType).Distinct().ToList();
                }
                if (model.ProjectStage != "-")
                {
                    Projects = Projects.Where(p => p.ProjectStage == model.ProjectStage).Distinct().ToList();
                }
                if (model.Country != "-")
                {
                    Projects = Projects.Where(p => p.Country == model.Country).Distinct().ToList();
                }
                if (model.City != "-")
                {
                    Projects = Projects.Where(p => p.City == model.City).Distinct().ToList();
                }

                //if (model.QuotationNo != "-")
                //{
                //    model.QuotationNo = model.QuotationNo.Replace('@', '/');
                //    Projects = (from p in Projects
                //                join q in _context.QuotationMasters on p.ProjectId equals q.ProjectId
                //                where q.QuotationNo.ToLower().Contains(model.QuotationNo.ToLower()) && q.RecEndDate == null
                //                select p).Distinct().ToList();
                //}

                //if (fromDate != null && toDate != null)
                //{

                //    var adjustedToDate = toDate.Value.Date.AddDays(1).AddMilliseconds(-1);
                //    Projects = (from p in Projects
                //                join q in _context.QuotationMasters on p.ProjectId equals q.ProjectId
                //                where q.ReleaseDate >= fromDate && q.ReleaseDate <= adjustedToDate && q.RecEndDate == null
                //                select p).Distinct().ToList();
                //}
                //else if (fromDate != null)
                //{
                //    Projects = (from p in Projects
                //                join q in _context.QuotationMasters on p.ProjectId equals q.ProjectId
                //                where q.ReleaseDate >= fromDate && q.RecEndDate == null
                //                select p).Distinct().ToList();
                //}
                //else if (toDate != null)
                //{
                //    var adjustedToDate = toDate.Value.Date.AddDays(1).AddMilliseconds(-1);
                //    Projects = (from p in Projects
                //                join q in _context.QuotationMasters on p.ProjectId equals q.ProjectId
                //                where q.ReleaseDate <= adjustedToDate && q.RecEndDate == null
                //                select p).Distinct().ToList();
                //}

                //if (model.ProductId != "-")
                //{
                //    Projects = (from p in Projects
                //                join h in _context.HardwareSetMasters on p.ProjectId equals h.ProjectId
                //                join hs in _context.HardwareSetDetails on h.HardwareSetId equals hs.HardwareSetId
                //                where hs.ProductId == model.ProductId && hs.RecEndDate == null && h.RecEndDate == null && h.IsDeleted != true
                //                select p).Distinct().ToList();
                //}
                if (model.UserId != "-")
                {
                    var user = await _context.Users.Where(s => s.UserId == model.UserId && s.RecEndDate == null).FirstAsync();
                    if (model.RetailFlag == false)
                    {
                        if (user.UserRole != "Admin" && user.UserRole != "Lead")
                        {
                            List<Project> data = new List<Project>();
                            data = (from p in Projects
                                    join pu in _context.ProjectUserMappings on p.ProjectId equals pu.ProjectId
                                    where pu.ExternalUserId == model.UserId && pu.RecEndDate == null
                                    select p).Distinct().ToList();

                            if (user.UserRole == "User")
                            {
                                List<Project> data1 = (from p in Projects
                                                       join pu in _context.ProjectUserAssignments on p.ProjectId equals pu.ProjectId
                                                       where pu.InternalUserId == model.UserId && pu.RecEndDate == null
                                                       select p).Distinct().ToList();

                                if (data1 != null && data1.Count > 0)
                                {
                                    data = data.Union(data1).Distinct().ToList();
                                }
                            }
                            Projects = data;
                        }
                    }
                }

                List<ProjectsFilterModel> projectsFilterModels = new List<ProjectsFilterModel>();
                List<ProjectsFilterModel> lstProjectsWithUser = (
                    from p in Projects
                    join c in _context.Companies on p.CompanyId equals c.CompanyId
                    join u in _context.Users on p.LastUpdatedBy equals u.UserId
                    //join ds in _context.DoorScheduleMasters on p.ProjectId equals ds.ProjectID into doorgroup
                    where c.RecEndDate == null && u.RecEndDate == null

                    select new ProjectsFilterModel
                    {
                        ProjectId = p.ProjectId,
                        ProjectName = p.ProjectName,
                        CompanyId = p.CompanyId,
                        ConstructionProject = p.ConstructionProject,
                        CompanyName = c.CompanyName,
                        ProjectOwner = u.FirstName + " " + u.LastName,
                        CreatedDate = p.CreatedDate,
                        LastModifiedDate = p.LastModifiedDate.Value,
                        RetailFlag = p.RetailFlag,
                        IsArchived = p.IsArchived,
                        ProjectStatus = p.ProjectStatus,
                        ProjectValue = Math.Round(p.ProjectValue, 2, MidpointRounding.AwayFromZero),
                        ContactEmail = u.Email ?? "-",
                        ContactMobile = u.MobileNumber ?? "-",
                        //LatestQuotationNo = p.LatestQuotationNo ?? "-",
                        RevitUpload = p.RevitUpload,
                        //DoorCount = p.DoorCount,      
                        //LatestScheduleRevision = doorgroup.Where(d1 => d1.RecEndDate == null).Select(d1 => d1.ScheduleRevision).OrderByDescending(d1 => d1).FirstOrDefault()
                    }).OrderByDescending(p => p.LastModifiedDate).Distinct().ToList();

                List<ProjectsFilterModel> lstProjectsWithContact = (
                    from p in Projects
                    join c in _context.Companies on p.CompanyId equals c.CompanyId
                    join cc in _context.CompanyContact on p.LastUpdatedBy equals cc.CompanyContactID
                    //join ds in _context.DoorScheduleMasters on p.ProjectId equals ds.ProjectID into doorgroup
                    where c.RecEndDate == null && cc.RecEndDate == null
                    select new ProjectsFilterModel
                    {
                        ProjectId = p.ProjectId,
                        ProjectName = p.ProjectName,
                        CompanyId = p.CompanyId,
                        CompanyName = c.CompanyName,
                        ProjectOwner = cc.ContactName,
                        ConstructionProject = p.ConstructionProject,
                        ProjectStatus = p.ProjectStatus,
                        CreatedDate = p.CreatedDate,
                        LastModifiedDate = p.LastModifiedDate.Value,
                        RetailFlag = p.RetailFlag,
                        IsArchived = p.IsArchived,
                        ProjectValue = Math.Round(p.ProjectValue, 2, MidpointRounding.AwayFromZero),
                        ContactEmail = cc.EmailID ?? "-",
                        ContactMobile = cc.MobileNo1 ?? "-",
                        //LatestQuotationNo = p.LatestQuotationNo ?? "-",
                        //DoorCount = p.DoorCount,
                        RevitUpload = p.RevitUpload,
                        //LatestScheduleRevision = doorgroup.Where(d1 => d1.RecEndDate == null).Select(d1 => d1.ScheduleRevision).OrderByDescending(d1 => d1).FirstOrDefault()
                    }).OrderByDescending(p => p.LastModifiedDate).Distinct().ToList();
                projectsFilterModels = lstProjectsWithUser.Union(lstProjectsWithContact).ToList();
                if (projectsFilterModels.Count > 0)
                {
                    projectsFilterModels = projectsFilterModels.OrderBy(s => s.ProjectName).ToList();

                    if (model.ProjectStatus == "Archive")
                    {
                        projectsFilterModels = projectsFilterModels.Where(s => s.IsArchived == true).ToList();
                    }
                    else if (model.ProjectStatus == "Active")
                    {
                        projectsFilterModels = projectsFilterModels.Where(s => s.IsArchived == false).ToList();
                    }
                }

                projectsFilterModels = projectsFilterModels
                        .Where(s => s.RetailFlag == model.RetailFlag)
                        .ToList();


                projectsFilterModels = projectsFilterModels.OrderByDescending(p => p.LastModifiedDate).ToList();

                response.TotalRecords = projectsFilterModels.Count;
                response.ProjectData = projectsFilterModels.Skip((model.PageNumber - 1) * model.ItemsPerPage).Take(model.ItemsPerPage).ToList();

            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetProjectsFilter", ex.Message);
            }
            return response;
        }




        private DateTime getDate(string date)
        {
            string[] dateFormats = new[] { "yyyy/MM/dd", "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "yyyy-dd-MM", "MM-dd-yyyy", "dd-MM-yy", "MM-dd-yy", "d-M-yy", "d-MM-yy", "dd-M-yy", "dd-M-yyyy", "d-M-yyyy", "d-MM-yyyy", "MM/dd/yyyyHH:mm:ss" };
            CultureInfo provider = new CultureInfo("en-US");
            DateTime dt = DateTime.ParseExact(date, dateFormats, provider, DateTimeStyles.AdjustToUniversal);
            return dt;
        }

        [Authorize]
        [HttpPost("GetAssetsFilter")]
        public async Task<ActionResult<AssetFilterResponseModel>> GetAssetsFilter([FromBody] AssetFilterRequestModel model)
        {
            AssetFilterResponseModel response = new AssetFilterResponseModel();

            try
            {
                var query = from a in _context.Assets
                            join c in _context.AssetCategories on a.AssetCategory equals c.AssetCategoryId
                            join sc in _context.AssetSubCategories on a.AssetSubCategory equals sc.AssetSubCategoryId
                            join t in _context.AssetTypes on a.AssetType equals t.AssetTypeId
                            where a.RecEndDate == null
                            select new AssetFilterModel
                            {
                                Id = a.Id,
                                AssetId = a.AssetId,
                                AssetName = a.AssetName,

                                AssetCategoryId = a.AssetCategory,
                                AssetCategoryName = c.AssetCategoryName,

                                AssetSubCategoryId = a.AssetSubCategory,
                                AssetSubCategoryName = sc.AssetSubCategoryName,

                                AssetTypeId = a.AssetType,
                                AssetTypeName = t.AssetTypeName,

                                AssetDescription = a.AssetDescription,
                                Status = a.Status,

                                CreatedDate=a.CreatedDate
                            };

  
                if (!string.IsNullOrEmpty(model.AssetName))
                    query = query.Where(a => a.AssetName.ToLower().Contains(model.AssetName.ToLower()));

                if (!string.IsNullOrEmpty(model.AssetCategoryId))
                    query = query.Where(a => a.AssetCategoryId == model.AssetCategoryId);

                if (!string.IsNullOrEmpty(model.AssetSubCategoryId))
                    query = query.Where(a => a.AssetSubCategoryId == model.AssetSubCategoryId);

                if (!string.IsNullOrEmpty(model.AssetTypeId))
                    query = query.Where(a => a.AssetTypeId == model.AssetTypeId);

                if (!string.IsNullOrEmpty(model.Status))
                    query = query.Where(a => a.Status == model.Status);

                response.TotalRecords = await query.CountAsync();

      
                response.AssetData = await query
                    .OrderByDescending(x=>x.CreatedDate)
                    .Skip((model.PageNumber - 1) * model.ItemsPerPage)
                    .Take(model.ItemsPerPage)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetAssetsFilter", ex.Message);
                return StatusCode(500, "Error while filtering assets");
            }

            return Ok(response);
        }
    }

        public class ProjectFilterResponseModel
    {
        public int TotalRecords { get; set; } = 0;
        public List<ProjectsFilterModel> ProjectData { get; set; }
    }

    public class CompanyListModel
    {
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
    }

    public class CityListModel
    {
        public string CityName { get; set; }
    }

    public class ProjectListModel
    {
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public bool RevitUpload { get; set; }
    }

    public class ProjectsFilterModel
    {
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string? ConstructionProject { get; set; }
        public int LatestScheduleRevision { get; set; }
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string ProjectOwner { get; set; }
        public string ProjectStatus { get; set; } = "-";
        public string LastUpdatedBy { get; set; }
        public string? LatestQuotationNo { get; set; } = "-";
        public int? DoorCount { get; set; } = 0;
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public bool IsArchived { get; internal set; }
        public double ProjectValue { get; set; } = 0;
        public bool RetailFlag { get; set; }
        public string ContactEmail { get; set; } = "-";
        public string ContactMobile { get; set; } = "-";
        public bool RevitUpload { get; set; } = true;
        public DateTime? QuotationDate { get; set; }
        public string To { get; set; }
        public string EmailAddress { get; set; }
        public int? QuotationRevision { get; set; }
        public string QuotationId { get; set; }
        public int? ScheduleRevision { get; set; }
    }

    public class ProjectsFilterRequestModel
    {
        public string ProjectNo { get; set; } = "-";
        public string ProjectId { get; set; } = "-";
        public string CompanyId { get; set; } = "-";
        public string ConstructionProject { get; set; } = "-";
        public string ProductId { get; set; } = "-";
        public string UserId { get; set; } = "-";
        public string ProjectStatus { get; set; } = "-";
        public string BuildingType { get; set; } = "-";
        public string ProjectStage { get; set; } = "-";
        public string Country { get; set; } = "-";
        public string City { get; set; } = "-";
        public string QuotationNo { get; set; } = "-";
        public string FromDate { get; set; } = "-";
        public string ToDate { get; set; } = "-";
        public int PageNumber { get; set; } = 1;
        public int ItemsPerPage { get; set; } = 10;
        public bool RetailFlag { get; set; } = false;
    }


    public class AssetFilterRequestModel
    {
        public string? AssetName { get; set; }
        public string? AssetCategoryId { get; set; }
        public string? AssetSubCategoryId { get; set; }
        public string? AssetTypeId { get; set; }
        public string? Status { get; set; }

        public int PageNumber { get; set; }
        public int ItemsPerPage { get; set; }
    }

    public class AssetFilterResponseModel
    {
        public int TotalRecords { get; set; } = 0;
        public List<AssetFilterModel> AssetData { get; set; }
    }

    public class AssetFilterModel
    {
        public Guid Id { get; set; }
        public string AssetId { get; set; }
        public string AssetName { get; set; }

        public string AssetCategoryId { get; set; }
        public string AssetCategoryName { get; set; }

        public string AssetSubCategoryId { get; set; }
        public string AssetSubCategoryName { get; set; }

        public string AssetTypeId { get; set; }
        public string AssetTypeName { get; set; }

        public string AssetDescription { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
