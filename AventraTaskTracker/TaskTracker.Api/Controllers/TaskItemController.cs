using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Services;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class TaskItemController : ControllerBase
    {
        private readonly ILogger<TaskItemController> _logger;
        private readonly ITaskItemService _taskItem;

        public record CreateUpdateTaskItemRequest(string Title, string? Description, int? AssignedUserId);
        public record UpdateTaskStatusRequest(TaskItemStatus Status);

        public TaskItemController(ILogger<TaskItemController> logger, ITaskItemService taskItem)
        {
            _logger = logger;
            _taskItem = taskItem;
        }

        [HttpGet(Name = "GetTaskItems")]
        public async Task<ActionResult<IReadOnlyList<TaskItem>>> GetTaskItems(CancellationToken cancellationToken)
        {
            var taskItems = await _taskItem.GetAllAsync(cancellationToken);
            return Ok(taskItems);
        }

        [HttpGet("project/{projectId:int}")]
        public async Task<ActionResult<IReadOnlyList<TaskItem>>> GetByProjectId(
            int projectId,
            CancellationToken cancellationToken)
        {
            var tasks = await _taskItem.GetByProjectIdAsync(
                projectId, cancellationToken);

            return tasks is null ? NotFound() : Ok(tasks);
        }

        [HttpPost("project/{projectId:int}")]
        public async Task<ActionResult<TaskItem>> Create(
            int projectId,
            CreateUpdateTaskItemRequest request,
            CancellationToken cancellationToken)
        {
            var task = await _taskItem.CreateAsync(
                projectId,
                request.Title,
                request.Description,
                request.AssignedUserId,
                cancellationToken);

            if (task is null)
                return NotFound();

            return CreatedAtAction(
                nameof(GetByProjectId),
                new { projectId },
                task);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TaskItem>> Update(
            int id,
            CreateUpdateTaskItemRequest request,
            CancellationToken cancellationToken)
        {
            var task = await _taskItem.UpdateAsync(
                id,
                request.Title,
                request.Description,
                request.AssignedUserId,
                cancellationToken);

            return task is null ? NotFound() : Ok(task);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<ActionResult<TaskItem>> UpdateStatus(
            int id,
            UpdateTaskStatusRequest request,
            CancellationToken cancellationToken)
        {
            if (!Enum.IsDefined(typeof(TaskItemStatus), request.Status))
                return BadRequest("Invalid task status.");

            var task = await _taskItem.UpdateStatusAsync(
                id, request.Status, cancellationToken);

            return task is null ? NotFound() : Ok(task);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var deleted = await _taskItem.DeleteAsync(id, cancellationToken);

            return deleted ? NoContent() : NotFound();
        }
    }
}
