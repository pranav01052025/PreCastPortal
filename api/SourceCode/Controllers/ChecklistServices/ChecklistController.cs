
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SourceCode.Controllers.ChecklistServices.ChecklistApi.DTOs;
using SourceCode.Data;
using SourceCode.Models.Checklist;
using System.ComponentModel.DataAnnotations;


namespace SourceCode.Controllers.ChecklistServices
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChecklistController : ControllerBase
    {
        private readonly SilverShoreDBContext _context;

        public ChecklistController(SilverShoreDBContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }


        [HttpGet("GetAllChecklists")]
        public async Task<IActionResult> GetAllChecklists()
        {
            try
            {
                var checklists = await _context.Checklist
                    .Where(c => c.RecEndDate == null) 
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();
                var checklistIds = checklists.Select(c => c.ChecklistId).ToList();

                var mappings = await _context.ChecklistItemMapping
                    .Where(m => checklistIds.Contains(m.ChecklistId))
                    .ToListAsync();

                var itemIds = mappings.Select(m => m.ChecklistItemId).Distinct().ToList();

                var items = await _context.ChecklistItems
                    .Where(i => itemIds.Contains(i.ChecklistItemId) && i.RecEndDate == null)
                    .ToListAsync();

      //          var options = await _context.ChecklistItemOptions
      //.Where(o => itemIds.Contains(o.ChecklistItemId) && o.RecEndDate == null)
      //.ToListAsync();


                var response = checklists.Select(c => new
                {
                    c.ChecklistId,
                    c.ChecklistName,
                    c.ProjectId,
                    c.UserId,
                    c.RecStartDate,
                    c.RecEndDate,
                    c.CreatedAt,
                    //c.UpdatedAt,

                    Items = mappings
             .Where(m => m.ChecklistId == c.ChecklistId)
             .Join(items,
                   m => m.ChecklistItemId,
                   i => i.ChecklistItemId,
                   (m, i) => i)
             .Select(i => new
             {
                 i.ChecklistItemId,
                 i.Question,
                 i.categoryId,
                 i.SpecificationType,
                 i.YesNo,
                 i.Value,
                 i.FromValue,
                 i.ToValue,
                 i.EvaluationMethod,
                 i.ImageUrl,
                 i.RecStartDate,
                 i.RecEndDate,
                 i.CreatedAt,
                 //i.UpdatedAt,

                 //Options = options
                 //    .Where(o => o.ChecklistItemId == i.ChecklistItemId)
                 //    .Select(o => new
                 //    {
                 //        o.ChecklistItemOptionId,
                 //        o.OptionText,
                 //        o.CreatedAt,
                 //        o.UpdatedAt
                 //    }).ToList()
             }).ToList()
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error fetching checklists",
                    Details = ex.Message
                });
            }
        }

        [HttpGet("GetAllChecklists/{userId}")]
        public async Task<IActionResult> GetAllChecklists(string userId)
        {
            try
            {
                var checklists = await _context.Checklist
                    .Where(c => c.UserId == userId && c.RecEndDate == null)
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();

                var checklistIds = checklists.Select(c => c.ChecklistId).ToList();

                var mappings = await _context.ChecklistItemMapping
                    .Where(m => checklistIds.Contains(m.ChecklistId))
                    .ToListAsync();
                var itemIds = mappings.Select(m => m.ChecklistItemId).Distinct().ToList();

                var items = await _context.ChecklistItems
                    .Where(i => itemIds.Contains(i.ChecklistItemId) && i.RecEndDate == null)
                    .ToListAsync();

                var categories = await _context.ChecklistCategory
      .Where(c => c.RecEndDate == null)
      .ToListAsync();





                //var options = await _context.ChecklistItemOptions
                //    .Where(o => itemIds.Contains(o.ChecklistItemId))
                //    .ToListAsync();

                var userIds = checklists.Select(c => c.UserId).Distinct().ToList();
                var users = await _context.Users
                    .Where(u => userIds.Contains(u.UserId))
                    .Select(u => new { u.UserId, u.Email, u.FirstName, u.LastName })
                    .ToListAsync();


                var response = checklists.Select(c => new
                {
                    c.ChecklistId,
                    c.ChecklistName,
                    c.ProjectId,
                    c.UserId,

                    CreatedByEmail = users.FirstOrDefault(u => u.UserId == c.UserId)?.Email ?? "-",

                    CreatedByName = users.FirstOrDefault(u => u.UserId == c.UserId) != null
         ? $"{users.First(u => u.UserId == c.UserId).FirstName} {users.First(u => u.UserId == c.UserId).LastName}"
         : "-",

                    c.RecStartDate,
                    c.RecEndDate,
                    c.CreatedAt,
                    c.UpdatedAt,

                    Items = mappings
         .Where(m => m.ChecklistId == c.ChecklistId)
         .Join(items,
               m => m.ChecklistItemId,
               i => i.ChecklistItemId,
               (m, i) => i)
         .Select(i => new
         {
             i.ChecklistItemId,
             i.Question,
             i.categoryId,
             categoryName = categories
            .FirstOrDefault(cat => cat.categoryId == i.categoryId)
            ?.categoryName,

             i.SpecificationType,
             i.YesNo,
             i.Value,
             i.FromValue,
             i.ToValue,
             i.EvaluationMethod,
             i.ImageUrl,
             i.RecStartDate,
             i.RecEndDate,
             i.CreatedAt,
             i.UpdatedAt,

             //Options = options
             //    .Where(o => o.ChecklistItemId == i.ChecklistItemId)
             //    .Select(o => new
             //    {
             //        o.ChecklistItemOptionId,
             //        o.OptionText,
             //        o.CreatedAt,
             //        o.UpdatedAt
             //    }).ToList()

         }).ToList()
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error fetching checklists",
                    Details = ex.Message
                });
            }
        }

      

        [HttpGet("GetChecklistById/{checklistId}")]
        public async Task<IActionResult> GetChecklistById(Guid checklistId)
        {
            try
            {
                var checklist = await _context.Checklist
                    .Where(c => c.ChecklistId == checklistId && c.RecEndDate == null)
                    .FirstOrDefaultAsync();

                if (checklist == null)
                    return NotFound("Checklist not found");

                var mappings = await _context.ChecklistItemMapping
    .Where(m => m.ChecklistId == checklistId)
    .ToListAsync();
                var itemIds = mappings.Select(m => m.ChecklistItemId).Distinct().ToList();

                var items = await _context.ChecklistItems
                    .Where(i => itemIds.Contains(i.ChecklistItemId) && i.RecEndDate == null)
                    .ToListAsync();       


                //var options = await _context.ChecklistItemOptions
                //    .Where(o => itemIds.Contains(o.ChecklistItemId))
                //    .ToListAsync();


                var response = new
                {
                    checklist.ChecklistId,
                    checklist.ChecklistName,
                    checklist.UserId,
                    checklist.ProjectId,
                    checklist.RecStartDate,
                    checklist.RecEndDate,
                    checklist.CreatedAt,
                    checklist.UpdatedAt,

                    Items = mappings
         .Where(m => m.ChecklistId == checklistId)
         .Join(items,
               m => m.ChecklistItemId,
               i => i.ChecklistItemId,
               (m, i) => i)
         .Select(i => new
         {
             i.ChecklistItemId,
             i.Question,
             i.categoryId,
             i.SpecificationType,
             i.YesNo,
             i.Value,
             i.FromValue,
             i.ToValue,
             i.EvaluationMethod,
             i.ImageUrl,
             i.RecStartDate,
             i.RecEndDate,
             i.CreatedAt,
             i.UpdatedAt,

             //Options = options
             //    .Where(o => o.ChecklistItemId == i.ChecklistItemId)
             //    .Select(o => new
             //    {
             //        o.ChecklistItemOptionId,
             //        o.OptionText,
             //        o.CreatedAt,
             //        o.UpdatedAt
             //    }).ToList()
         }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error fetching checklist",
                    Details = ex.Message
                });
            }
        }

        [HttpGet("GetAllChecklistsForAdmin")]
        public async Task<IActionResult> GetAllChecklistsForAdmin()
        {
            try
            {
                var checklists = await _context.Checklist
                    .Where(c => c.RecEndDate == null)
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();

                var checklistIds = checklists.Select(c => c.ChecklistId).ToList();
                var mappings = await _context.ChecklistItemMapping
                    .Where(m => checklistIds.Contains(m.ChecklistId))
                    .ToListAsync();

                var itemIds = mappings.Select(m => m.ChecklistItemId).Distinct().ToList();
                var items = await _context.ChecklistItems
                    .Where(i => itemIds.Contains(i.ChecklistItemId) && i.RecEndDate == null)
                    .ToListAsync();

                var categories = await _context.ChecklistCategory
                    .Where(c => c.RecEndDate == null)
                    .ToListAsync();

                var userIds = checklists.Select(c => c.UserId).Distinct().ToList();
                var users = await _context.Users
                    .Where(u => userIds.Contains(u.UserId))
                    .Select(u => new { u.UserId, u.Email, u.FirstName, u.LastName })
                    .ToListAsync();

                var response = checklists.Select(c => new
                {
                    c.ChecklistId,
                    c.ChecklistName,
                    c.ProjectId,
                    c.UserId,
                    CreatedByEmail = users.FirstOrDefault(u => u.UserId == c.UserId)?.Email ?? "-",
                    CreatedByName = users.FirstOrDefault(u => u.UserId == c.UserId) != null
                        ? $"{users.First(u => u.UserId == c.UserId).FirstName} {users.First(u => u.UserId == c.UserId).LastName}"
                        : "-",
                    c.RecStartDate,
                    c.RecEndDate,
                    c.CreatedAt,
                    c.UpdatedAt,
                    Items = mappings
                        .Where(m => m.ChecklistId == c.ChecklistId)
                        .Join(items, m => m.ChecklistItemId, i => i.ChecklistItemId, (m, i) => i)
                        .Select(i => new
                        {
                            i.ChecklistItemId,
                            i.Question,
                            i.categoryId,
                            categoryName = categories.FirstOrDefault(cat => cat.categoryId == i.categoryId)?.categoryName,
                            i.SpecificationType,
                            i.YesNo,
                            i.Value,
                            i.FromValue,
                            i.ToValue,
                            i.EvaluationMethod,
                            i.ImageUrl,
                            i.RecStartDate,
                            i.RecEndDate,
                            i.CreatedAt,
                            i.UpdatedAt,
                        }).ToList()
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error fetching checklists", Details = ex.Message });
            }
        }


        [HttpPost("CreateChecklist")]
        public async Task<IActionResult> CreateChecklist([FromBody] CreateChecklistRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var exists = await _context.Checklist
                    .FirstOrDefaultAsync(c =>
                        c.ChecklistName.ToLower() == dto.ChecklistName.ToLower().Trim() &&
                        c.UserId == dto.UserId &&
                        c.RecEndDate == null);

                if (exists != null)
                    return Conflict(new { Message = "Checklist already exists" });

                var checklist = new Checklist
                {
                    ChecklistId = Guid.NewGuid(),
                    ChecklistName = dto.ChecklistName,
                    ProjectId = dto.ProjectId,
                    UserId = dto.UserId,
                    RecStartDate = DateTime.UtcNow,
                    RecEndDate = null,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Checklist.Add(checklist);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    ChecklistId = checklist.ChecklistId,
                    Message = "Checklist created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


      

        [HttpPost("UpdateChecklist")]
        public async Task<IActionResult> UpdateChecklist([FromBody] UpdateChecklistRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var now = DateTime.UtcNow;

                var existing = await _context.Checklist
                    .FirstOrDefaultAsync(c => c.ChecklistId == dto.ChecklistId && c.RecEndDate == null);

                if (existing == null)
                    return NotFound("Checklist not found");

                var duplicate = await _context.Checklist
    .FirstOrDefaultAsync(c =>
        c.ChecklistName.ToLower() == dto.ChecklistName.ToLower().Trim() &&
        c.UserId == dto.UserId &&
        c.ChecklistId != dto.ChecklistId &&  
        c.RecEndDate == null);

                if (duplicate != null)
                    return Conflict(new { Message = "Checklist with this name already exists" });
             
                var oldMappings = await _context.ChecklistItemMapping
            .Where(m => m.ChecklistId == dto.ChecklistId)
            .ToListAsync();


                existing.RecEndDate = now;
                existing.UpdatedAt = now;

                var newChecklist = new Checklist
                {
                    ChecklistId = Guid.NewGuid(),
                    ChecklistName = dto.ChecklistName,
                    UserId = dto.UserId,
                    ProjectId = dto.ProjectId,
                    RecStartDate = now,
                    RecEndDate = null,
                    CreatedAt = existing.CreatedAt,
                    UpdatedAt = now
                };

                _context.Checklist.Add(newChecklist);

                await _context.SaveChangesAsync();

                foreach (var oldMapping in oldMappings)
                {
                    _context.ChecklistItemMapping.Add(new ChecklistItemMapping
                    {
                        Id = Guid.NewGuid(),
                        ChecklistId = newChecklist.ChecklistId,
                        ChecklistItemId = oldMapping.ChecklistItemId,
                        CreatedAt = now
                    });
                }
                await _context.SaveChangesAsync();



                return Ok(new
                {
                    Message = "Checklist updated successfully",
                    ChecklistId = newChecklist.ChecklistId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("DeleteChecklist/{checklistId}")]
        public async Task<IActionResult> DeleteChecklist(Guid checklistId)
        {
            try
            {
                var checklist = await _context.Checklist
                    .FirstOrDefaultAsync(c => c.ChecklistId == checklistId && c.RecEndDate == null);

                if (checklist == null)
                    return NotFound(new { Message = "Checklist not found" });

                var now = DateTime.UtcNow;

             
                checklist.RecEndDate = now;
                checklist.UpdatedAt = now;

                var mappings = await _context.ChecklistItemMapping
                    .Where(m => m.ChecklistId == checklistId)
                    .ToListAsync();

                var itemIds = mappings.Select(m => m.ChecklistItemId).Distinct().ToList();

                foreach (var itemId in itemIds)
                {
                    var usedElsewhere = await _context.ChecklistItemMapping
                        .AnyAsync(m => m.ChecklistItemId == itemId && m.ChecklistId != checklistId);

                    if (!usedElsewhere)
                    {
                        var item = await _context.ChecklistItems
                            .FirstOrDefaultAsync(i => i.ChecklistItemId == itemId && i.RecEndDate == null);

                        if (item != null)
                        {
                            item.RecEndDate = now;
                            item.UpdatedAt = now;
                        }
                    }
                }

                _context.ChecklistItemMapping.RemoveRange(mappings);

                await _context.SaveChangesAsync();

                return Ok(new { Message = "Checklist deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error deleting checklist",
                    Details = ex.Message
                });
            }
        }
    }




    namespace ChecklistApi.DTOs
    {
        public class CreateChecklistRequestDto
        {
            [Required(ErrorMessage = "Checklist name is required")]
            public string ChecklistName { get; set; } = string.Empty;

            public string ProjectId { get; set; } = string.Empty;

            [Required(ErrorMessage = "User ID is required")]
            public string UserId { get; set; } = string.Empty;

            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }

            [Required(ErrorMessage = "At least one item is required")]
            public List<CreateChecklistItemDto> Items { get; set; } = new();
        }

        public class CreateChecklistItemDto
        {
            [Required(ErrorMessage = "Question is required")]
            public string Question { get; set; } = string.Empty;

            public string? SpecificationType { get; set; }

            public string? Value { get; set; }

            public bool? YesNo { get; set; }

            public int? FromValue { get; set; }
            public int? ToValue { get; set; }

            public string? EvaluationMethod { get; set; }

            public string? ImageUrl { get; set; }

            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }

            public List<CreateChecklistOptionDto> Options { get; set; } = new();
        }

        public class CreateChecklistOptionDto
        {
            [Required(ErrorMessage = "Option text is required")]
            public string OptionText { get; set; } = string.Empty;
        }

        public class ChecklistResponseDto
        {
            public Guid ChecklistId { get; set; }
            public string ChecklistName { get; set; } = string.Empty;
            public string UserId { get; set; } = string.Empty;
            public string ProjectId { get; set; } = string.Empty;
            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public List<ChecklistItemResponseDto> Items { get; set; } = new();
        }

        public class ChecklistItemResponseDto
        {
            public Guid ChecklistItemId { get; set; }
            public string Question { get; set; } = string.Empty;
            public bool YesNo { get; set; }
            public string? Value { get; set; }
            public string? ImageUrl { get; set; }
            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public List<ChecklistOptionResponseDto> Options { get; set; } = new();
        }

        public class ChecklistOptionResponseDto
        {
            public Guid ChecklistOptionId { get; set; }
            public string OptionText { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
        }

       
        public class UpdateChecklistRequestDto
        {
            [Required]
            public Guid ChecklistId { get; set; }

            public string ChecklistName { get; set; } = string.Empty;
            public string UserId { get; set; } = string.Empty;
            public string ProjectId { get; set; } = string.Empty;  
            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }
            public List<UpdateChecklistItemDto> Items { get; set; } = new();
        }

        public class UpdateChecklistItemDto
        {
            public Guid? ChecklistItemId { get; set; }

            public string Question { get; set; } = string.Empty;

            public string? SpecificationType { get; set; }

            public string? Value { get; set; }

            public bool? YesNo { get; set; }

            public int? FromValue { get; set; }
            public int? ToValue { get; set; }

            public string? EvaluationMethod { get; set; }

            public string? ImageUrl { get; set; }

            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }

            public List<UpdateChecklistOptionDto> Options { get; set; } = new();
        }

        public class UpdateChecklistOptionDto
        {
            public Guid? ChecklistItemOptionId { get; set; }
            public string OptionText { get; set; } = string.Empty;
        }
    }
}
