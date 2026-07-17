using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Interfaces;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories
{
    public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<TaskItem?> GetByIdWithDetailsAsync(Guid id)
        {
            return await DbSet
                .AsNoTracking()
                .Include(t => t.Project)
                .Include(t => t.Assignments)
                    .ThenInclude(a => a.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IReadOnlyList<TaskItem>> GetAllWithProjectAsync()
        {
            return await DbSet
                .AsNoTracking()
                .Include(t => t.Project)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<TaskItem>> GetByProjectIdAsync(Guid projectId)
        {
            return await DbSet
                .AsNoTracking()
                .Include(t => t.Project)
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<TaskItem>> GetByStatusAsync(TaskStatusEnum status)
        {
            return await DbSet
                .AsNoTracking()
                .Include(t => t.Project)
                .Where(t => t.Status == status)
                .ToListAsync();
        }
    }
}
