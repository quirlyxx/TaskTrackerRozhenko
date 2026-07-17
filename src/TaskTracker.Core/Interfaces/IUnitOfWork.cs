namespace TaskTracker.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProjectRepository Projects { get; }
        ITaskRepository Tasks { get; }
        IUserRepository Users { get; }

        Task AssignUserToTaskAsync(Guid taskId, Guid userId);

        Task<bool> IsUserAssignedAsync(Guid taskId, Guid userId);

        Task<int> SaveChangesAsync();
    }
}
