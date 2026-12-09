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
    public class ProjectController : ControllerBase
    {
        private readonly ILogger<ProjectController> _logger;
        private readonly IProjectService _projects;

        public record CreateUpdateProjectRequest(string Name, string? Description);

        public ProjectController(ILogger<ProjectController> logger, IProjectService projects)
        {
            _logger = logger;
            _projects = projects;
        }

        [HttpGet(Name = "GetProjects")]
        public async Task<ActionResult<IReadOnlyList<Project>>> GetProjects(CancellationToken cancellationToken)
        {
            var projects = await _projects.GetAllAsync(cancellationToken);
            return Ok(projects);
        }

        [HttpGet("{id:int}", Name = "GetProjectById")]
        public async Task<ActionResult<Project>> GetById(int id, CancellationToken cancellationToken)
        {
            var project = await _projects.GetByIdAsync(id, cancellationToken);
            return project is null ? NotFound() : Ok(project);
        }

        [HttpPost(Name = "CreateProject")]
        public async Task<ActionResult<Project>> Create(
            CreateUpdateProjectRequest request,
            CancellationToken cancellationToken)
        {
            var project = await _projects.CreateAsync(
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
            var project = await _projects.UpdateAsync(
                id, request.Name, request.Description, cancellationToken);

            return project is null ? NotFound() : Ok(project);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var deleted = await _projects.DeleteAsync(id, cancellationToken);

            return deleted ? NoContent() : NotFound();
        }
    }
}
