using TaskTracker.Core.Entities;

namespace TaskTracker.Core.Interfaces
{
    public interface ITaskRepository : IGenericRepository<TaskItem>
    {
        Task<TaskItem?> GetByIdWithDetailsAsync(Guid id);

        Task<IReadOnlyList<TaskItem>> GetAllWithProjectAsync();

        Task<IReadOnlyList<TaskItem>> GetByProjectIdAsync(Guid projectId);

        Task<IReadOnlyList<TaskItem>> GetByStatusAsync(TaskStatusEnum status);
    }
}
