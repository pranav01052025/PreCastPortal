using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SourceCode.Data;
using SourceCode.Models.ContactHub;

namespace SourceCode.Controllers.CompanyServices
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyContactController : ControllerBase
    {
        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;

        public CompanyContactController(SilverShoreDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        /// <param name="objAddJobTitleClass">Object of AddJobTitle Class</param>
        /// <returns></returns>
        [HttpPost("AddJobTitle")]
        //[AllowAnonymous]
        public async Task<IActionResult> AddJobTitle([FromBody] JobTitleDetail objAddJobTitleClass)
        {
            try
            {
                JobTitle objJobTitleClass = new JobTitle();

                bool isJobTitleExists = _context.JobTitle.Where(u => u.JobTitleID == objAddJobTitleClass.JobTitleID).Any();

                if (_context.JobTitle == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Something went wrong while adding new Job Title."
                    });
                }

                if (_context.JobTitle.Any(cr => cr.JobTitleName.ToLower() == objAddJobTitleClass.JobTitleName.ToLower() && cr.RecEndDate == null))
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Job Title Name already exists."
                    });
                }

                string message = string.Empty;

                if (!isJobTitleExists)
                {
                    message = "Job Title added successfully.";

                    string strJobTitleID = await GenerateJobTitleID(_context);
                    objJobTitleClass.JobTitleID = strJobTitleID;
                }

                objJobTitleClass.Id = Guid.NewGuid();
                objJobTitleClass.JobTitleName = objAddJobTitleClass.JobTitleName.Trim();
                objJobTitleClass.JobTitleDetails = objAddJobTitleClass.JobTitleDetails.Trim();
                objJobTitleClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objJobTitleClass.RecEndDate = null;
                objJobTitleClass.IsActive = true;
                objJobTitleClass.RecBy = objAddJobTitleClass.RecBy;

                _context.JobTitle.Add(objJobTitleClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = message
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("AddJobTitle", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while adding new Job Title.");
            }
        }

        [HttpPost("UpdateJobTitle")]
        public ActionResult<JobTitle> UpdateJobTitle([FromBody] JobTitleDetail objAddJobTitleClass)
        {
            try
            {
                if (objAddJobTitleClass == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Please fill the required details while updating."
                    });
                }

                if (_context.JobTitle.Any(cr => cr.JobTitleName.ToLower() == objAddJobTitleClass.JobTitleName.ToLower() && cr.JobTitleID != objAddJobTitleClass.JobTitleID && cr.RecEndDate == null))
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Job Title Name already exists."
                    });
                }

                JobTitle updateJobTitle = _context.JobTitle
                    .Where(x => x.RecEndDate == null && x.IsActive == true && x.JobTitleID == objAddJobTitleClass.JobTitleID)
                    .First();

                updateJobTitle.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();

                JobTitle objJobTitleClass = new JobTitle();

                objJobTitleClass.Id = Guid.NewGuid();
                objJobTitleClass.JobTitleID = objAddJobTitleClass.JobTitleID;
                objJobTitleClass.JobTitleName = objAddJobTitleClass.JobTitleName.Trim();
                objJobTitleClass.JobTitleDetails = objAddJobTitleClass.JobTitleDetails.Trim();
                objJobTitleClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objJobTitleClass.RecEndDate = null;
                objJobTitleClass.IsActive = objAddJobTitleClass.IsActive;
                objJobTitleClass.RecBy = objAddJobTitleClass.RecBy;

                _context.JobTitle.Add(objJobTitleClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Job Title details updated successfully."
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("UpdateJobTitle", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while updating Job Title details.");
            }
        }

        [HttpGet("GetAllJobTitle")]
        public async Task<ActionResult<IEnumerable<JobTitle>>> GetAllJobTitle()
        {
            try
            {
                List<JobTitle> JobTitleList = await _context.JobTitle
                    .Where(x => x.RecEndDate == null && x.IsActive == true)
                    .OrderByDescending(x => x.JobTitleID)
                    .ToListAsync();

                if (JobTitleList.Count > 0)
                {
                    return Ok(JobTitleList);
                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Job Title not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetAllJobTitle", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while getting all Job Title");
            }
        }

        [HttpGet("GetJobTitleByJobTitleID")]
        public async Task<ActionResult<IEnumerable<JobTitle>>> GetJobTitleByJobTitleID([FromQuery] GetID objGetIDClass)
        {
            try
            {
                List<JobTitleDetail> objJobTitleClass = await (from JobTitle in _context.JobTitle
                                                               where JobTitle.RecEndDate == null
                                                               && JobTitle.JobTitleID == objGetIDClass.ID && JobTitle.IsActive == true
                                                               orderby JobTitle.RecStartDate ascending

                                                               select new JobTitleDetail
                                                               {
                                                                   JobTitleName = JobTitle.JobTitleName,
                                                                   JobTitleDetails = JobTitle.JobTitleDetails,
                                                               }).ToListAsync();

                if (objJobTitleClass != null)
                {
                    return Ok(objJobTitleClass);
                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Job Title not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ViewJobTitleDetailsByJobTitleId", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Job Title details by JobTitleID.");
            }
        }

      
        /// <param name="objSilverShoreDBContext"></param>
        /// <returns>JobTitleID</returns>
        private async Task<string> GenerateJobTitleID(SilverShoreDBContext objSilverShoreDBContext)
        {
            try
            {
                string strJobTitleID;
                long count = 0;
                count = await objSilverShoreDBContext.JobTitle.Select(u => u.JobTitleID).Distinct().CountAsync();

                if (count != null && count != 0)
                {
                    long nextNumber = count + 1;
                    string nextStrNumber = nextNumber.ToString();
                    strJobTitleID = string.Concat("JTID", nextStrNumber.PadLeft(5, '0'));

                    if (await objSilverShoreDBContext.JobTitle.Where(h => h.JobTitleID == strJobTitleID).AnyAsync())
                    {
                        count = await objSilverShoreDBContext.JobTitle.Select(u => u.JobTitleID).CountAsync();
                        nextNumber = count + 1;
                        nextStrNumber = nextNumber.ToString().PadLeft(5, '0');
                        return strJobTitleID = string.Concat("JTID", nextStrNumber);
                    }

                    return strJobTitleID;
                }
                else
                { return strJobTitleID = "JTID00001"; }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GenerateJobTitleID", ex.Message);
                return string.Empty;
            }
        }

        [HttpPost("DeleteJobTitle")]
        public async Task<IActionResult> DeleteJobTitle([FromBody] GetID objGetID)
        {
            try
            {
                JobTitle objJobTitleClass = await _context.JobTitle
                    .Where(x => x.RecEndDate == null && x.JobTitleID == objGetID.ID)
                    .FirstAsync();

                if (objJobTitleClass == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Job Title not found"
                    });
                }
                else
                {
                    objJobTitleClass.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Job Title deleted successfully"
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("DeleteJobTitle", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while deleting Job Title.");
            }
        }

      
    }

    public class JobTitleDetail
    {
        public string JobTitleID { get; set; }
        public string JobTitleName { get; set; }
        public string JobTitleDetails { get; set; }
        public bool IsActive { get; set; }
        public DateTime RecStartDate { get; set; }
        public string RecBy { get; set; }
    }

    public class CompanyContactProjectDetails
    {
        public string CompanyContactProjectID { get; set; }
        public List<ContactParametersData> ContactParameters { get; set; }
        public List<ProjectParametersData> ProjectParameters { get; set; }
        public string CompanyContactID { get; set; }
        public string ProjectID { get; set; }
        public DateTime RecStartDate { get; set; }
        public string RecBy { get; set; }
    }

    public class ContactParametersData
    {
        public string ContactParameterValue { get; set; }
    }

    public class ProjectParametersData
    {
        public string ProjectParameterValue { get; set; }
    }
}
