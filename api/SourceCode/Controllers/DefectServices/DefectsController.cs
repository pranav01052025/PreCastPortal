using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SourceCode.Data;
using SourceCode.Models.Defect;

namespace SourceCode.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DefectsController : ControllerBase
    {
        private readonly SilverShoreDBContext _context;

        public DefectsController(SilverShoreDBContext context)
        {
            _context = context;
        }



        [HttpPost("update")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateDefect([FromForm] UpdateDefectDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body is null");

                if (dto.Id == Guid.Empty)
                    return BadRequest("Invalid defect Id");

                var defect = await _context.Defects
                    .Include(d => d.DefectAttachments)
                    .FirstOrDefaultAsync(d => d.Id == dto.Id);

                if (defect == null)
                    return NotFound("Defect not found");

               
                defect.DefectTitle = dto.DefectTitle ?? defect.DefectTitle;
                defect.DefectDescription = dto.DefectDescription ?? defect.DefectDescription;
                defect.Severity = dto.Severity ?? defect.Severity;
                defect.Status = dto.Status ?? defect.Status;
                defect.AssignedTo = dto.AssignedTo ?? defect.AssignedTo;
                defect.AssetId = dto.AssetId ?? defect.AssetId;
                defect.ProjectId = dto.ProjectId ?? defect.ProjectId;

                defect.RecBy = dto.RecBy ?? defect.RecBy;
                defect.RecStartDate = DateTime.UtcNow;
                defect.RecEndDate = null;

                if (dto.Files != null && dto.Files.Count > 0)
                {
                    var folderPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "Assets",
                        "Uploads"
                    );

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    foreach (var file in dto.Files)
                    {
                        if (file.Length > 0)
                        {
                            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var fullPath = Path.Combine(folderPath, uniqueFileName);

                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var attachment = new DefectAttachment
                            {
                                Id = Guid.NewGuid(),
                                DefectId = defect.Id,
                                FileName = file.FileName,
                                FilePath = Path.Combine("Assets", "Uploads", uniqueFileName).Replace("\\", "/"),
                                FileType = file.ContentType,
                                FileSize = file.Length,
                                RecBy = dto.RecBy,
                                RecStartDate = DateTime.UtcNow,
                                RecEndDate=null
                            };

                            _context.DefectAttachments.Add(attachment);
                        }
                    }
                }

                await _context.SaveChangesAsync();

              
                var result = new
                {
                    defect.Id,
                    defect.DefectId,
                    defect.DefectTitle,
                    defect.Status,
                    Attachments = defect.DefectAttachments?.Select(a => new
                    {
                        a.Id,
                        a.FileName,
                        a.FilePath
                    })
                };

                return Ok(new
                {
                    message = "Defect updated successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error updating defect",
                    error = ex.Message
                });
            }
        }


        // ========================= CREATE DEFECT =========================
        //[HttpPost("create")]
        //[Consumes("multipart/form-data")] //  REQUIRED
        //public async Task<IActionResult> CreateDefect([FromForm] CreateDefectDto dto)
        //{
        //    try
        //    {
        //        if (dto == null)
        //            return BadRequest("Request body is null");

        //        if (string.IsNullOrWhiteSpace(dto.Title))
        //            return BadRequest("Title is required");

        //        if (string.IsNullOrWhiteSpace(dto.AssetId))
        //            return BadRequest("AssetId is required");

        //        if (string.IsNullOrWhiteSpace(dto.Status))
        //            return BadRequest("Status is required");

        //        if (string.IsNullOrWhiteSpace(dto.RecBy))
        //            return BadRequest("RecBy is required");

        //        var lastDefect = await _context.Defects
        //            .OrderByDescending(d => d.DefectId)
        //            .FirstOrDefaultAsync();

        //        int nextNumber = 1;

        //        if (lastDefect != null && !string.IsNullOrEmpty(lastDefect.DefectId))
        //        {
        //            var numberPart = lastDefect.DefectId.Substring(2);
        //            if (int.TryParse(numberPart, out int lastNumber))
        //            {
        //                nextNumber = lastNumber + 1;
        //            }
        //        }

        //        string newDefectId = $"DF{nextNumber.ToString("D4")}";

        //        var defect = new Defect
        //        {
        //            Id = Guid.NewGuid(),
        //            DefectId = newDefectId,
        //            AssetId = dto.AssetId,
        //            ProjectId = dto.ProjectId,
        //            DefectTitle = dto.Title,
        //            DefectDescription = dto.Description,
        //            Severity = dto.Severity,
        //            AssignedTo = dto.AssignedTo,
        //            Status = dto.Status,
        //            RecBy = dto.RecBy,
        //            RecStartDate = DateTime.UtcNow
        //        };

        //        _context.Defects.Add(defect);
        //        await _context.SaveChangesAsync();

        //        // ================= FILE UPLOAD =================
        //        if (dto.Files != null && dto.Files.Count > 0)
        //        {
        //            var folderPath = Path.Combine(Directory.GetCurrentDirectory(),"Assets","Uploads");

        //            if (!Directory.Exists(folderPath))
        //                Directory.CreateDirectory(folderPath);

        //            foreach (var file in dto.Files)
        //            {
        //                if (file.Length > 0)
        //                {
        //                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        //                    var fullPath = Path.Combine(folderPath, fileName);

        //                    using (var stream = new FileStream(fullPath, FileMode.Create))
        //                    {
        //                        await file.CopyToAsync(stream);
        //                    }

        //                    var attachment = new DefectAttachment
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DefectId = defect.Id,
        //                        FileName = file.FileName,
        //                        FilePath = fileName,
        //                        FileType = file.ContentType,
        //                        FileSize = file.Length,
        //                        RecBy = dto.RecBy,
        //                        RecStartDate = DateTime.UtcNow
        //                    };

        //                    _context.DefectAttachments.Add(attachment);
        //                }
        //            }




        //            await _context.SaveChangesAsync();
        //        }

        //        return Ok(new
        //        {
        //            message = "Defect created successfully",
        //            data = defect
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            message = "Error creating defect",
        //            error = ex.Message
        //        });
        //    }
        //}


        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateDefect([FromForm] CreateDefectDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body is null");

                if (string.IsNullOrWhiteSpace(dto.Title))
                    return BadRequest("Title is required");

                if (string.IsNullOrWhiteSpace(dto.AssetId))
                    return BadRequest("AssetId is required");

                if (string.IsNullOrWhiteSpace(dto.Status))
                    return BadRequest("Status is required");

                if (string.IsNullOrWhiteSpace(dto.RecBy))
                    return BadRequest("RecBy is required");

                // ================= DEFECT ID GENERATION =================
                var lastDefect = await _context.Defects
                    .OrderByDescending(d => d.DefectId)
                    .FirstOrDefaultAsync();

                int nextNumber = 1;

                if (lastDefect != null && !string.IsNullOrEmpty(lastDefect.DefectId))
                {
                    var numberPart = lastDefect.DefectId.Substring(2);
                    if (int.TryParse(numberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                string newDefectId = $"DF{nextNumber.ToString("D4")}";

                // ================= SAVE DEFECT =================
                var defect = new Defect
                {
                    Id = Guid.NewGuid(),
                    DefectId = newDefectId,
                    AssetId = dto.AssetId,
                    ProjectId = dto.ProjectId,
                    DefectTitle = dto.Title,
                    DefectDescription = string.IsNullOrWhiteSpace(dto.Description)? null: dto.Description,
                    Severity = dto.Severity,
                    AssignedTo = dto.AssignedTo,
                    Status = dto.Status,
                    RecBy = dto.RecBy,
                    RecStartDate = DateTime.UtcNow
                };

                _context.Defects.Add(defect);
                await _context.SaveChangesAsync();

                // ================= FILE UPLOAD =================
                if (dto.Files != null && dto.Files.Count > 0)
                {
                    var folderPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "Assets",
                        "Uploads"
                    );

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    foreach (var file in dto.Files)
                    {
                        if (file.Length > 0)
                        {
                            // unique file name
                            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                            var fullPath = Path.Combine(folderPath, uniqueFileName);

                            // save file to disk
                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // save in DB
                            var attachment = new DefectAttachment
                            {
                                Id = Guid.NewGuid(),
                                DefectId = defect.Id,
                                FileName = file.FileName, // original name
                                FilePath = Path.Combine("Assets", "Uploads", uniqueFileName).Replace("\\", "/"), // 🔥 important
                                FileType = file.ContentType,
                                FileSize = file.Length,
                                RecBy = dto.RecBy,
                                RecStartDate = DateTime.UtcNow
                            };

                            _context.DefectAttachments.Add(attachment);
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    message = "Defect created successfully",
                    defectId = defect.Id,
                    defectCode = defect.DefectId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating defect",
                    error = ex.Message
                });
            }
        }

        // ========================= GET ALL =========================
        [HttpGet("GetallDefects")]
        public async Task<IActionResult> GetAllDefects()
        {
            try
            {
                var defects = await _context.Defects
                    .Where(d => d.RecEndDate == null)
                    .Select(d => new
                    {
                        d.Id,
                        d.DefectTitle,
                        d.DefectDescription,
                        d.Severity,
                        d.Status,
                        d.AssignedTo,
                        d.AssetId,
                        
                        d.ProjectId,
                        d.RecBy,

                        LatestAction = _context.CorrectiveActions
                            .Where(a => a.DefectId == d.Id)
                            .OrderByDescending(a => a.ActionCompletedDate)
                            .Select(a => new
                            {
                                a.ActionDescription,
                                a.ActionStatus,
                                a.ActionTakenBy
                            })
                            .FirstOrDefault(),

                        ProjectName = _context.Projects
                            .Where(p => p.ProjectId == d.ProjectId)
                            .Select(p => p.ProjectName)
                            .FirstOrDefault(),
                       
                       DefectAttachment=_context.DefectAttachments
                                .Where(de=>de.DefectId==d.Id)
                                .Select(att=> new { 
                                    FileName=att.FileName,
                                    Date=att.RecStartDate,
                                    FilePath= $"{att.FilePath}",
                                    Id=att.Id
                                })
                                .ToList(),


                        d.RecStartDate,
                        d.RecEndDate
                    })
                    .ToListAsync();

                var result = defects.Select(d => new
                {
                    d.Id,

                    DefectTitle = d.DefectTitle,
                    DefectDescription = d.DefectDescription,
                    Severity = d.Severity,
                    Status = d.LatestAction != null ? d.LatestAction.ActionStatus : d.Status,
                    AssignedTo = d.AssignedTo,
                    d.AssetId,
                    d.ProjectId,
                    d.ProjectName,
                    d.RecBy,
                    d.RecStartDate,
                    DefectAttachment = d.DefectAttachment
        .Select(att => new
        {
            FileName = att.FileName,
            Date = att.Date,
            Id=att.Id,
            FilePath=att.FilePath
        })
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching defects",
                    error = ex.Message
                });
            }
        }

        // ========================= GET BY ID =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDefectById(Guid id)
        {
            var defect = await _context.Defects
                .Include(d => d.CorrectiveActions)
                .FirstOrDefaultAsync(d => d.Id == id && d.RecEndDate == null);

            if (defect == null)
                return NotFound("Defect not found");

            return Ok(defect);
        }

        // ========================= ASSIGN =========================
        [HttpPost("assign")]
        public async Task<IActionResult> AssignDefect([FromBody] AssignDefectDto dto)
        {
            var defect = await _context.Defects.FindAsync(dto.DefectId);

            if (defect == null)
                return NotFound("Defect not found");

            if (string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest("Status is required");

            defect.AssignedTo = dto.AssignedTo;
            defect.Status = dto.Status;
            defect.RecBy = dto.ActionTakenBy;
            defect.RecEndDate = DateTime.UtcNow;

            var action = new CorrectiveAction
            {
                Id = Guid.NewGuid(),
                DefectId = defect.Id,
                ActionDescription = $"Assigned to {dto.AssignedTo}",
                ActionTakenBy = dto.ActionTakenBy,
                ActionStatus = dto.Status,
                ActionCompletedDate = DateTime.UtcNow
            };

            _context.CorrectiveActions.Add(action);

            await _context.SaveChangesAsync();

            return Ok(defect);
        }

        // ========================= ADD ACTION =========================
        [HttpPost("add-action")]
        public async Task<IActionResult> AddAction([FromBody] CreateActionDto dto)
        {
            var defect = await _context.Defects.FindAsync(dto.DefectId);

            if (defect == null)
                return NotFound("Defect not found");

            var action = new CorrectiveAction
            {
                Id = Guid.NewGuid(),
                DefectId = dto.DefectId,
                ActionDescription = dto.ActionDescription,
                ActionTakenBy = dto.ActionTakenBy,
                ActionStatus = dto.ActionStatus,
                ActionCompletedDate = DateTime.UtcNow
            };
            _context.CorrectiveActions.Add(action);
            defect.Status = dto.ActionStatus;
            defect.RecBy = dto.ActionTakenBy;
            defect.RecEndDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(action);
        }

        // ========================= COMPLETE ACTION =========================
        [HttpPost("complete-action")]
        public async Task<IActionResult> CompleteAction([FromBody] CompleteActionDto dto)
        {
            var action = await _context.CorrectiveActions.FindAsync(dto.ActionId);

            if (action == null)
                return NotFound("Action not found");

            action.ActionStatus = dto.ActionStatus;
            action.ActionCompletedDate = DateTime.UtcNow;
            action.VerifiedBy = dto.VerifiedBy;
            action.VerifiedDate = DateTime.UtcNow;

            var defect = await _context.Defects
                .Include(d => d.CorrectiveActions)
                .FirstOrDefaultAsync(d => d.Id == action.DefectId);

            if (defect != null && defect.CorrectiveActions.All(a => a.ActionStatus == dto.ActionStatus))
            {
                defect.Status = dto.ActionStatus;
                defect.RecEndDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(action);
        }

        // ========================= CLOSE DEFECT =========================
        [HttpPost("close")]
        public async Task<IActionResult> CloseDefect([FromBody] CloseDefectDto dto)
        {
            var defect = await _context.Defects.FindAsync(dto.DefectId);

            if (defect == null)
                return NotFound("Defect not found");

            defect.Status = dto.Status;
            defect.RecBy = dto.ClosedBy;
            defect.RecEndDate = DateTime.UtcNow;

            var action = new CorrectiveAction
            {
                Id = Guid.NewGuid(),
                DefectId = defect.Id,
                ActionDescription = "Defect Closed",
                ActionTakenBy = dto.ClosedBy,
                ActionStatus = dto.Status,
                ActionCompletedDate = DateTime.UtcNow
            };

            _context.CorrectiveActions.Add(action);

            await _context.SaveChangesAsync();

            return Ok(defect);
        }

        [HttpDelete("delete-attachment/{id}")]
        public async Task<IActionResult> DeleteAttachment(Guid id)
        {
            var file = await _context.DefectAttachments.FindAsync(id);

            if (file == null)
                return NotFound(new { message = "File not found" });

            try
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                var fullPath = Path.Combine(folderPath, file.FilePath);

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                _context.DefectAttachments.Remove(file);
                await _context.SaveChangesAsync();

                return Ok(new { message = "File deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error deleting file",
                    error = ex.Message
                });
            }
        }



        [HttpPost("deleteDefect")]
        public async Task<IActionResult> DeleteDefect([FromBody] DeleteDefectDto dto)
        {
            try
            {
                var defect = await _context.Defects.FindAsync(dto.DefectId);

                if (defect == null)
                    return NotFound("Defect not found");

                // Already deleted check
                if (defect.RecEndDate != null)
                    return BadRequest("Defect already deleted");

                // Soft delete using RecEndDate
                defect.RecEndDate = DateTime.UtcNow;
                defect.RecBy = dto.DeletedBy;
                defect.Status = "Deleted";

                // Track action (recommended)
                var action = new CorrectiveAction
                {
                    Id = Guid.NewGuid(),
                    DefectId = defect.Id,
                    ActionDescription = "Defect Deleted",
                    ActionTakenBy = dto.DeletedBy,
                    ActionStatus = "Deleted",
                    ActionCompletedDate = DateTime.UtcNow
                };

                _context.CorrectiveActions.Add(action);

                await _context.SaveChangesAsync();

                return Ok(new { message = "Defect deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error deleting defect",
                    error = ex.Message
                });
            }
        }

        // ========================= USERS =========================
        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Where(u => u.IsActive)
                .Select(u => new
                {
                    FullName = u.FirstName + " " + u.LastName
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("GetProjects")]
        public async Task<IActionResult> GetProjects()
        {
            try
            {
                var projects = await _context.Projects
                    .Select(p => new
                    {
                        ProjectId = p.ProjectId,
                        ProjectName = p.ProjectName
                    })
                    .ToListAsync();

                return Ok(projects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching projects",
                    error = ex.Message
                });
            }
        }

        [HttpGet("GetAssets")]
        public async Task<IActionResult> GetAssets()
        {
            try
            {
                var assets = await _context.Assets
                    .Select(a => new
                    {
                        AssetId = a.AssetId,
                        AssetName = a.AssetName
                    })
                    .ToListAsync();

                return Ok(assets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching assets",
                    error = ex.Message
                });
            }
        }

        // GET checklist defects
        //[HttpGet("GetChecklistByDefectId/{defectId}")]
        //public async Task<IActionResult> GetChecklistByDefectId(Guid defectId)
        //{
        //    try
        //    {
        //        var defect = await _context.Defects
        //            .FirstOrDefaultAsync(d => d.Id == defectId);

        //        if (defect == null)
        //            return NotFound("Defect not found");

        //        var checklist = await _context.Checklists
        //            .Where(c => c.DefectId == defectId)
        //            .Select(c => new
        //            {
        //                c.Id,
        //                c.DefectId,
        //                c.ChecklistItem,
        //                c.Status,
        //                c.Remarks,
        //                c.RecBy,
        //                c.RecStartDate,
        //                c.RecEndDate
        //            })
        //            .ToListAsync();

        //        return Ok(new
        //        {
        //            DefectId = defectId,
        //            DefectTitle = defect.DefectTitle,
        //            Data = checklist
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            message = "Error fetching checklist",
        //            error = ex.Message
        //        });
        //    }
        //}
    }


    // ========================= DTOs =========================

    public class DeleteDefectDto
    {
        public Guid DefectId { get; set; }
        public string DeletedBy { get; set; }
    }
    public class CreateDefectDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Severity { get; set; }
        public string Status { get; set; }
        public string AssignedTo { get; set; }
        public string AssetId { get; set; }
        public string ProjectId { get; set; }
        public string RecBy { get; set; }

        public List<IFormFile>? Files { get; set; } 
    }
    public class CreateActionDto
    {
        public Guid DefectId { get; set; }
        public string ActionDescription { get; set; }
        public string ActionTakenBy { get; set; }
        public string ActionStatus { get; set; }
    }

    public class AssignDefectDto
    {
        public Guid DefectId { get; set; }
        public string AssignedTo { get; set; }
        public string ActionTakenBy { get; set; }
        public string Status { get; set; }
    }

    public class CompleteActionDto
    {
        public Guid ActionId { get; set; }
        public string ActionStatus { get; set; }
        public string VerifiedBy { get; set; }
    }

    public class CloseDefectDto
    {
        public Guid DefectId { get; set; }
        public string Status { get; set; }
        public string ClosedBy { get; set; }
    }

    public class UpdateDefectDto
    {
        public Guid Id { get; set; }
        public string? DefectTitle { get; set; }
        public string? DefectDescription { get; set; }
        public string? Severity { get; set; }
        public string? Status { get; set; }
        public string? ProjectId { get; set; }
        public string? AssignedTo { get; set; }
        public string RecBy { get; set; }
        public string? AssetId { get; set; }
        public List<IFormFile>? Files { get; set; }
    }
} 