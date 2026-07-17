using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Mapping;
using TaskTracker.Api.Middleware;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Interfaces;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public UsersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return Ok(users.Select(u => u.ToResponse()));
        }

        [HttpPost]
        public async Task<ActionResult<UserResponse>> Create([FromBody] CreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var userNameExists = await _unitOfWork.Users.UserNameExistsAsync(request.UserName);
            if (userNameExists)
            {
                throw new ConflictException($"Користувач з іменем '{request.UserName}' вже існує.");
            }

            var user = new User
            {
                UserName = request.UserName,
                Email = request.Email
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = user.Id }, user.ToResponse());
        }
    }
}
