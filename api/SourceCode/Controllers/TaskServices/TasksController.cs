using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using ProjectManagementAPI.Models;
using SourceCode.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml;


namespace ProjectManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly SilverShoreDBContext _context;

        public TaskController(SilverShoreDBContext context)
        {
            _context = context;
        }
        // GET: api/BuildingData
        [HttpGet]
        public async Task<ActionResult<IEnumerable<tasks>>> GetTasks([FromQuery] string projectId)
        {
            try
            {
                var buildingDatas = await _context.tasks
                    .Where(t => t.ProjectId == projectId)
                    .OrderBy(t => t.EndDate)
                    .ThenBy(t => t.EndDate.Month)
                    .ThenBy(t => t.EndDate.Year)
                    .ToListAsync();

                if (buildingDatas == null || !buildingDatas.Any())
                {
                    return NotFound("No tasks found for the given project ID.");
                }

                return Ok(buildingDatas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }


        // POST: api/BuildingData
        [HttpPost]
        public async Task<ActionResult<tasks>> AddTasks(tasks TaskData)
        {
            try
            {
                tasks taskData = new tasks
                {
                    ProjectId = TaskData.ProjectId,
                    UserId = TaskData.UserId,
                    Task = TaskData.Task,
                    TaskDescription = TaskData.TaskDescription,
                    startDate = TaskData.startDate,
                    EndDate = TaskData.EndDate,
                    AssignedTo = TaskData.AssignedTo,
                    Priority = TaskData.Priority,
                    Status = TaskData.Status,
                };

                await _context.tasks.AddAsync(taskData);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Task successfully created",
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("GetFilteredTasks")]
        public async Task<ActionResult<IEnumerable<tasks>>> GetFilteredTasks([FromBody] TaskFilter filter)
        {
            try
            {
                IQueryable<tasks> filteredTasks = _context.tasks;

                filteredTasks = filteredTasks.Where(t => t.ProjectId == filter.ProjectId);

                // Other filters remain the same
                if (!string.IsNullOrEmpty(filter.Task))
                {
                    filteredTasks = filteredTasks.Where(t => t.Task.ToLower().Contains(filter.Task.ToLower()));
                }

                if (!string.IsNullOrEmpty(filter.TaskDescription))
                {
                    filteredTasks = filteredTasks.Where(t => t.TaskDescription.ToLower().Contains(filter.TaskDescription.ToLower()));
                }

                if (!string.IsNullOrEmpty(filter.AssignedTo))
                {
                    filteredTasks = filteredTasks.Where(t => t.AssignedTo.ToLower().Contains(filter.AssignedTo.ToLower()));
                }

                if (!string.IsNullOrEmpty(filter.Status))
                {
                    filteredTasks = filteredTasks.Where(t => t.Status.ToLower().Contains(filter.Status.ToLower()));
                }

                if (filter.StartDate.HasValue)
                {
                    filteredTasks = filteredTasks.Where(t => t.startDate >= filter.StartDate.Value);
                }

                if (filter.EndDate.HasValue)
                {
                    filteredTasks = filteredTasks.Where(t => t.EndDate <= filter.EndDate.Value);
                }

                if (!string.IsNullOrEmpty(filter.Priority))
                {
                    filteredTasks = filteredTasks.Where(t => t.Priority.ToLower().Contains(filter.Priority.ToLower()));
                }

                // Sort by EndDate and other date criteria
                var result = await filteredTasks
                    .OrderBy(t => t.EndDate)
                    .ThenBy(t => t.EndDate.Month)
                    .ThenBy(t => t.EndDate.Year)
                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // DELETE: api/Task/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id, [FromQuery] string projectId)
        {
            try
            {
                var task = await _context.tasks
                    .Where(t => t.Id == id && t.ProjectId == projectId)
                    .FirstOrDefaultAsync();

                if (task == null)
                {
                    return NotFound(new { message = "Task not found." });
                }

                _context.tasks.Remove(task);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Task successfully deleted" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }


        // PUT: api/Task/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTask(int id, [FromBody] tasks updatedTask)
        {
            try
            {
                var task = await _context.tasks.FindAsync(id);

                if (task == null)
                {
                    return NotFound(new { message = "Task not found" });
                }

                task.ProjectId = updatedTask.ProjectId;
                task.UserId = updatedTask.UserId;
                task.Task = updatedTask.Task;
                task.TaskDescription = updatedTask.TaskDescription;
                task.startDate = updatedTask.startDate;
                task.EndDate = updatedTask.EndDate;
                task.AssignedTo = updatedTask.AssignedTo;
                task.Priority = updatedTask.Priority;
                task.Status = updatedTask.Status;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Task successfully updated" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/BuildingData
        //[HttpGet("GetDataForGantt")]
        //public async Task<ActionResult<IEnumerable<GanttChart>>> GetDataForGantt()
        //{
        //    try
        //    {
        //        var ganttData = await _context.tasks
        //            .OrderBy(t => t.Id)
        //            .Select(t => new GanttChart
        //            {
        //                pId = t.Task, 
        //                pName = t.TaskDescription, 
        //                pStart = t.startDate,
        //                pEnd = t.EndDate, 
        //                pRes = t.AssignedTo,
        //                pClass = t.Priority, 
        //            })
        //            .ToListAsync();

        //        return Ok(ganttData);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "Internal server error");
        //    }
        //}

        // GET Projects
        //    [HttpGet("GetProjects")]
        //    public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
        //    {
        //        try
        //        {
        //            var projects = await _context.projects
        //                .Where(t => t.RecEndDate == null)
        //                .OrderBy(t => t.ProjectName)
        //                .ThenBy(t => t.Id)
        //                .ToListAsync();

        //            if (projects == null || !projects.Any())
        //            {
        //                return NotFound("No projects found.");
        //            }

        //            return Ok(projects);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, "Internal server error");
        //        }
        //    }

        //    // GET Users
        //    [HttpGet("GetUsers")]
        //    public async Task<ActionResult<IEnumerable<Project>>> GetUsers()
        //    {
        //        try
        //        {
        //            var users = await _context.users
        //                .Where(t => t.RecEndDate == null)
        //                .OrderBy(t => t.UserName)
        //                .ThenBy(t => t.Id)
        //                .ToListAsync();

        //            if (users == null || !users.Any())
        //            {
        //                return NotFound("No users found.");
        //            }

        //            return Ok(users);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, "Internal server error");
        //        }
        //    }
        //}
        public class TaskFilter
        {
            public string ProjectId { get; set; }
            public string Task { get; set; }
            public string TaskDescription { get; set; }
            public string AssignedTo { get; set; }
            public string Status { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public string Priority { get; set; }
        }

        //public class GanttChart
        //{
        //    public string pId { get; set; }
        //    public string pName { get; set; }
        //    public string pRes { get; set; }
        //    public string pClass { get; set; }
        //    public DateTime? pStart { get; set; }
        //    public DateTime? pEnd { get; set; }
        //}

    }
}


