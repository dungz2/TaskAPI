using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MyTaskFlowAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class TasksController : BaseController
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        private Guid GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userId!);
        }

        // 🔥 GET TASK THEO WORKSPACE HOẶC FILTER
        [HttpGet]
        public async Task<IActionResult> GetTasks([FromQuery] Guid? workspaceId, [FromQuery] int? status, [FromQuery] Guid? assigneeId)
        {
            var currentUser = GetCurrentUser();
            var tasks = await _taskService.FilterTasksAsync(workspaceId, status, currentUser.Id, currentUser.IsAdmin, assigneeId);

            var result = tasks.Select(t => new
            {
                id = t.Id,
                title = t.Title,
                description = t._Description,
                status = t._Status,
                priority = t._Priority,
                dueDate = t.DUEDATE,
                createAt = t.CREATE_AT,
                updateAt = t.UPDATE_AT,
                assignedUserName = t.AssignedUser?.FullName ?? t.AssignedUser?.Email,
                assignedUserEmail = t.AssignedUser?.Email,
                assignedUserId = t.ASSIGNED_USERID
            });

            return Ok(result);
        }

        // 🔥 GET 1 TASK
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(Guid id)
        {
            var task = await _taskService.GetTaskAsync(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // 🔥 CREATE TASK
        [HttpPost]
        public async Task<IActionResult> CreateTask(Task_Item task)
        {
            var userId = GetUserId();

            var created = await _taskService.CreateTaskAsync(task, userId);

            return Ok(created);
        }

        // 🔥 UPDATE BASIC INFO
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(Guid id, Task_Item task)
        {
            if (id != task.Id)
                return BadRequest("Id mismatch");

            await _taskService.UpdateTaskAsync(task);

            return NoContent();
        }

        // 🔥 ASSIGN TASK
        [HttpPut("{id}/assign/{userId}")]
        public async Task<IActionResult> AssignTask(Guid id, Guid userId)
        {
            await _taskService.AssignTaskAsync(id, userId);
            return Ok();
        }

        // 🔥 UPDATE STATUS
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] int status)
        {
            await _taskService.UpdateStatusAsync(id, status);
            return Ok();
        }

        // 🔥 DELETE (SOFT)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            await _taskService.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}
