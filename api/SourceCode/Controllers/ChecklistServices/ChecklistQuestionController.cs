using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using SourceCode.Controllers.ChecklistServices.QuestionChecklistApi.DTOs;
using SourceCode.Data;
using SourceCode.Models.Checklist;
using System.ComponentModel.DataAnnotations;

namespace SourceCode.Controllers.ChecklistServices
{

    namespace SourceCode.Controllers.ChecklistServices
    {
        [Route("api/[controller]")]
        [ApiController]
        public class ChecklistQuestionController : ControllerBase
        {
            private readonly SilverShoreDBContext _context;

            public ChecklistQuestionController(SilverShoreDBContext context)
            {
                _context = context ?? throw new ArgumentNullException(nameof(context));
            }

            [HttpGet("GetQuestionById/{checklistItemId}")]
            public async Task<IActionResult> GetQuestionById(Guid checklistItemId)
            {
                try
                {
                    var question = await _context.ChecklistItems
                        .FirstOrDefaultAsync(q =>
                            q.ChecklistItemId == checklistItemId &&
                            q.RecEndDate == null);

                    if (question == null)
                        return NotFound("Question not found");

                    var checklistIds = await _context.ChecklistItemMapping
                        .Where(m => m.ChecklistItemId == checklistItemId)
                        .Select(m => m.ChecklistId)
                        .ToListAsync();

                    var category = await _context.ChecklistCategory
           .FirstOrDefaultAsync(c => c.categoryId == question.categoryId);

                    return Ok(new
                    {
                        question.ChecklistItemId,
                        question.Question,
                        question.categoryId,
                        //category.categoryName,
                        categoryName = category?.categoryName,
                        question.SpecificationType,
                        question.Value,
                        question.YesNo,
                        question.FromValue,
                        question.ToValue,
                        question.EvaluationMethod,
                        question.ImageUrl,
                        question.CreatedAt,
                        question.UpdatedAt,
                        ChecklistIds = checklistIds,
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        Message = "Error fetching question",
                        Details = ex.Message
                    });
                }
            }


            [HttpPost("CreateQuestion")]
            public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionRequestDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var normalizedQuestion = dto.Question.Trim().ToLower();

                    var existingQuestion = await _context.ChecklistItems
                        .FirstOrDefaultAsync(q =>
                            q.Question.ToLower() == normalizedQuestion &&
                            q.RecEndDate == null);

                    if (existingQuestion != null)
                    {
                        return Conflict(new
                        {
                            Message = "This question already exists. Please use a different question."
                        });
                    }

                    var question = new CheckListItems
                    {
                        ChecklistItemId = Guid.NewGuid(),
                        Question = dto.Question,
                        categoryId = dto.categoryId,
                        SpecificationType = dto.SpecificationType,
                        Value = dto.Value,
                        YesNo = dto.YesNo,
                        FromValue = dto.FromValue,
                        ToValue = dto.ToValue,
                        EvaluationMethod = dto.EvaluationMethod,

                        RecStartDate = DateTime.UtcNow,
                        RecEndDate = null,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.ChecklistItems.Add(question);
                    await _context.SaveChangesAsync();

                    foreach (var checklistId in dto.ChecklistIds)
                    {
                        var mapping = new ChecklistItemMapping
                        {
                            Id = Guid.NewGuid(),
                            ChecklistId = checklistId,
                            ChecklistItemId = question.ChecklistItemId,
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.ChecklistItemMapping.Add(mapping);
                    }

                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        QuestionId = question.ChecklistItemId,
                        Message = "Question created successfully"
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        Message = "Error creating question",
                        Details = ex.Message
                    });
                }
            }


            [HttpPost("UpdateQuestion")]
            public async Task<IActionResult> UpdateQuestion([FromBody] UpdateQuestionRequestDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var now = DateTime.UtcNow;

                    var existing = await _context.ChecklistItems
                        .FirstOrDefaultAsync(q => q.ChecklistItemId == dto.ChecklistItemId && q.RecEndDate == null);

                    if (existing == null)
                        return NotFound("Question not found");

                    existing.RecEndDate = now;
                    existing.UpdatedAt = now;

                    var newQuestion = new CheckListItems
                    {
                        ChecklistItemId = Guid.NewGuid(),
                        Question = dto.Question,
                        categoryId = dto.categoryId,
                        SpecificationType = dto.SpecificationType,
                        Value = dto.Value,
                        YesNo = dto.YesNo,
                        FromValue = dto.FromValue,
                        ToValue = dto.ToValue,
                        EvaluationMethod = dto.EvaluationMethod,

                        RecStartDate = now,
                        RecEndDate = null,
                        CreatedAt = now,
                        UpdatedAt = now
                    };

                    _context.ChecklistItems.Add(newQuestion);
                    await _context.SaveChangesAsync();

                    var oldMappings = await _context.ChecklistItemMapping
                        .Where(m => m.ChecklistItemId == dto.ChecklistItemId)
                        .ToListAsync();

                    _context.ChecklistItemMapping.RemoveRange(oldMappings);

                    foreach (var checklistId in dto.ChecklistIds)
                    {
                        _context.ChecklistItemMapping.Add(new ChecklistItemMapping
                        {
                            Id = Guid.NewGuid(),
                            ChecklistId = checklistId,
                            ChecklistItemId = newQuestion.ChecklistItemId,
                            CreatedAt = now
                        });
                    }

                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        Message = "Question updated successfully",
                        QuestionId = newQuestion.ChecklistItemId
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

            [HttpDelete("DeleteQuestion/{checklistItemId}")]
            public async Task<IActionResult> DeleteQuestion(Guid checklistItemId)
            {
                try
                {
                    var question = await _context.ChecklistItems
                        .FirstOrDefaultAsync(q => q.ChecklistItemId == checklistItemId && q.RecEndDate == null);

                    if (question == null)
                        return NotFound(new { Message = "Question not found" });

                    var now = DateTime.UtcNow;


                    question.RecEndDate = now;
                    question.UpdatedAt = now;

                    var mappings = await _context.ChecklistItemMapping
                        .Where(m => m.ChecklistItemId == checklistItemId)
                        .ToListAsync();

                    _context.ChecklistItemMapping.RemoveRange(mappings);

                    await _context.SaveChangesAsync();

                    return Ok(new { Message = "Question deleted successfully" });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        Message = "Error deleting question",
                        Details = ex.Message
                    });
                }
            }

            [HttpPost("CreateChecklistCategory")]
            public async Task<IActionResult> CreateChecklistCategory([FromBody] CreateCategoryRequestDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var normalizedCategory = dto.CategoryName.Trim().ToLower();

                    var existingCategory = await _context.ChecklistCategory
                        .FirstOrDefaultAsync(q =>
                            q.categoryName.ToLower() == normalizedCategory &&
                            q.RecEndDate == null);

                    if (existingCategory != null)
                    {
                        return Conflict(new
                        {
                            Message = "This category already exists. Please use a different category."
                        });
                    }
                    var category = new ChecklistCategory
                    {
                        categoryId = Guid.NewGuid(),
                        categoryName = dto.CategoryName,
                        RecStartDate = DateTime.UtcNow,
                        RecEndDate = null,

                    };
                    _context.ChecklistCategory.Add(category);
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        categoryId = category.categoryId,
                        categoryName = category.categoryName,
                        Message = "category created successfully"
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        Message = "Error creating category",
                        Details = ex.Message
                    });
                }
            }

            [HttpGet("GetChecklistCategory")]
            public async Task<IActionResult> GetChecklistCategory()
            {
                try
                {
                    var checklistcategory = await _context.ChecklistCategory
                        .Where(c => c.RecEndDate == null)
                        .ToListAsync();

                    var response = checklistcategory.Select(c => new
                    {
                        c.categoryId,
                        c.categoryName,
                    }).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        Message = "Error Fetching category",
                        Details = ex.Message
                    });
                }
            }
        }

    }
        

    namespace QuestionChecklistApi.DTOs
    {
        public class CreateQuestionRequestDto
        {
            public string Question { get; set; } = string.Empty;

            public string? SpecificationType { get; set; }

            public string? Value { get; set; }
            public bool? YesNo { get; set; }

            public decimal? FromValue { get; set; }
            public decimal? ToValue { get; set; }

            public string? EvaluationMethod { get; set; }

            public List<Guid> ChecklistIds { get; set; } = new();
            [Required]
            public Guid categoryId { get; set; }

        }

        public class UpdateQuestionRequestDto
        {
            public Guid ChecklistItemId { get; set; }
            [Required]
            public Guid categoryId { get; set; }

            public string Question { get; set; }

            public string? SpecificationType { get; set; }

            public string? Value { get; set; }
            public bool? YesNo { get; set; }

            public decimal? FromValue { get; set; }
            public decimal? ToValue { get; set; }

            public string? EvaluationMethod { get; set; }

            public List<Guid> ChecklistIds { get; set; } = new();
        }
        public class CreateCategoryRequestDto
        {
            public string CategoryName { get; set; }
        }

       

    }
}