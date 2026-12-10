using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Services;
using TaskTracker.Domain.Entities;
using TaskTracker.Api.Contracts;
using FluentValidation;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class TaskItemController : ControllerBase
    {
        private readonly ILogger<TaskItemController> _logger;
        private readonly ITaskItemService _taskItem;
        private readonly IValidator<CreateUpdateTaskItemRequest> _requestValidator;
        private readonly IValidator<AssignUserRequest> _assignUserRequestValidator;

        public TaskItemController(ILogger<TaskItemController> logger, ITaskItemService taskItem,
            IValidator<CreateUpdateTaskItemRequest> requestValidator,
            IValidator<AssignUserRequest> assignUserRequestValidator)
        {
            _logger = logger;
            _taskItem = taskItem;
            _requestValidator = requestValidator;
            _assignUserRequestValidator = assignUserRequestValidator;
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
            var validation = await _requestValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                var errors = validation.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray());

                return BadRequest(new ValidationProblemDetails(errors));
            }

            if (!await _taskItem.IsAssignedUserValidAsync(
                request.AssignedUserId, cancellationToken))
            {
                return BadRequest(new
                {
                    message = $"User {request.AssignedUserId} does not exist."
                });
            }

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
            var validation = await _requestValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                var errors = validation.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray());

                return BadRequest(new ValidationProblemDetails(errors));
            }

            if (!await _taskItem.IsAssignedUserValidAsync(
                request.AssignedUserId, cancellationToken))
            {
                return BadRequest(new
                {
                    message = $"User {request.AssignedUserId} does not exist."
                });
            }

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

        [HttpPatch("{id:int}/assignUser")]
        public async Task<ActionResult<TaskItem>> AssignUser(
            int id,
            AssignUserRequest request,
            CancellationToken cancellationToken)
        {
            var validation = await _assignUserRequestValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                var errors = validation.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray());

                return BadRequest(new ValidationProblemDetails(errors));
            }

            if (!await _taskItem.IsAssignedUserValidAsync(
                request.AssignedUserId, cancellationToken))
            {
                return BadRequest(new
                {
                    message = $"User {request.AssignedUserId} does not exist."
                });
            }

            var task = await _taskItem.AssignUserAsync(
                id, request.AssignedUserId, cancellationToken);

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
