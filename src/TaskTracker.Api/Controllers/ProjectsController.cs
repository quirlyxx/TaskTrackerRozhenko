using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Mapping;
using TaskTracker.Api.Middleware;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Interfaces;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProjectsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetAll()
        {
            var projects = await _unitOfWork.Projects.GetAllAsync();
            return Ok(projects.Select(p => p.ToResponse()));
        }

        [HttpPost]
        public async Task<ActionResult<ProjectResponse>> Create([FromBody] CreateProjectRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var codeExists = await _unitOfWork.Projects.CodeExistsAsync(request.Code);
            if (codeExists)
            {
                throw new ConflictException($"Проєкт з кодом '{request.Code}' вже існує.");
            }

            var project = new Project
            {
                Name = request.Name,
                Code = request.Code,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = project.Id }, project.ToResponse());
        }
    }
}
