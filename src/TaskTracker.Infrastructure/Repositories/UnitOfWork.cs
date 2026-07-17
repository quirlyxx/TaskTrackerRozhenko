using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Interfaces;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private bool _disposed;

        private IProjectRepository? _projects;
        private ITaskRepository? _tasks;
        private IUserRepository? _users;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IProjectRepository Projects => _projects ??= new ProjectRepository(_context);
        public ITaskRepository Tasks => _tasks ??= new TaskRepository(_context);
        public IUserRepository Users => _users ??= new UserRepository(_context);

        public async Task AssignUserToTaskAsync(Guid taskId, Guid userId)
        {
            var assignment = new UserTaskAssignment
            {
                TaskId = taskId,
                UserId = userId,
                AssignedAt = DateTime.UtcNow
            };

            await _context.UserTaskAssignments.AddAsync(assignment);
        }

        public async Task<bool> IsUserAssignedAsync(Guid taskId, Guid userId)
        {
            return await _context.UserTaskAssignments
                .AsNoTracking()
                .AnyAsync(a => a.TaskId == taskId && a.UserId == userId);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _context.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
