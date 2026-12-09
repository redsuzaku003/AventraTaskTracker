using Azure.Core;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Contracts;
using TaskTracker.Api.Services;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly ILogger<ProjectController> _logger;
        private readonly IProjectService _project;
        private readonly IValidator<CreateUpdateProjectRequest> _requestValidator;

        public ProjectController(ILogger<ProjectController> logger, IProjectService projects,
            IValidator<CreateUpdateProjectRequest> requestValidator)
        {
            _logger = logger;
            _project = projects;
            _requestValidator = requestValidator;
        }

        [HttpGet(Name = "GetProjects")]
        public async Task<ActionResult<IReadOnlyList<Project>>> GetProjects(CancellationToken cancellationToken)
        {
            var projects = await _project.GetAllAsync(cancellationToken);
            return Ok(projects);
        }

        [HttpGet("{id:int}", Name = "GetProjectById")]
        public async Task<ActionResult<Project>> GetById(int id, CancellationToken cancellationToken)
        {
            var project = await _project.GetByIdAsync(id, cancellationToken);
            return project is null ? NotFound() : Ok(project);
        }

        [HttpPost(Name = "CreateProject")]
        public async Task<ActionResult<Project>> Create(
            CreateUpdateProjectRequest request,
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

            var project = await _project.CreateAsync(
                request.Name,
                request.Description,
                cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Project>> Update(
            int id,
            CreateUpdateProjectRequest request,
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

            var project = await _project.UpdateAsync(
                id, request.Name, request.Description, cancellationToken);

            return project is null ? NotFound() : Ok(project);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var deleted = await _project.DeleteAsync(id, cancellationToken);

            return deleted ? NoContent() : NotFound();
        }
    }
}
