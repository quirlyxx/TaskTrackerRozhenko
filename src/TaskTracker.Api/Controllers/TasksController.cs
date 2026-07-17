using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Mapping;
using TaskTracker.Api.Middleware;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Interfaces;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public TasksController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponse>>> GetAll([FromQuery] TaskStatusEnum? status)
        {
            var tasks = status.HasValue
                ? await _unitOfWork.Tasks.GetByStatusAsync(status.Value)
                : await _unitOfWork.Tasks.GetAllWithProjectAsync();

            return Ok(tasks.Select(t => t.ToResponse()));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TaskResponse>> GetById(Guid id)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(id);
            if (task is null)
            {
                throw new NotFoundException($"Завдання з Id '{id}' не знайдено.");
            }

            return Ok(task.ToResponse());
        }

        [HttpPost]
        public async Task<ActionResult<TaskResponse>> Create([FromBody] CreateTaskRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var project = await _unitOfWork.Projects.GetByIdAsync(request.ProjectId);
            if (project is null)
            {
                throw new NotFoundException($"Проєкт з Id '{request.ProjectId}' не знайдено.");
            }

            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                ProjectId = request.ProjectId,
                Status = TaskStatusEnum.Todo
            };

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            var created = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(task.Id);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, created!.ToResponse());
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<TaskResponse>> Update(Guid id, [FromBody] UpdateTaskRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task is null)
            {
                throw new NotFoundException($"Завдання з Id '{id}' не знайдено.");
            }

            if (request.Title is not null)
            {
                task.Title = request.Title;
            }

            if (request.Description is not null)
            {
                task.Description = request.Description;
            }

            if (request.Status.HasValue)
            {
                task.Status = request.Status.Value;
            }

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            var updated = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(id);
            return Ok(updated!.ToResponse());
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task is null)
            {
                throw new NotFoundException($"Завдання з Id '{id}' не знайдено.");
            }

            _unitOfWork.Tasks.Delete(task);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{taskId:guid}/assign/{userId:guid}")]
        public async Task<IActionResult> Assign(Guid taskId, Guid userId)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task is null)
            {
                throw new NotFoundException($"Завдання з Id '{taskId}' не знайдено.");
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user is null)
            {
                throw new NotFoundException($"Користувача з Id '{userId}' не знайдено.");
            }

            var alreadyAssigned = await _unitOfWork.IsUserAssignedAsync(taskId, userId);
            if (alreadyAssigned)
            {
                throw new ConflictException("Цей користувач вже призначений на дане завдання.");
            }

            await _unitOfWork.AssignUserToTaskAsync(taskId, userId);
            await _unitOfWork.SaveChangesAsync();

            var updated = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(taskId);
            return Ok(updated!.ToResponse());
        }
    }
}
