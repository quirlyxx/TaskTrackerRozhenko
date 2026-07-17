using TaskTracker.Core.Entities;

namespace TaskTracker.Core.Interfaces
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<bool> CodeExistsAsync(string code, Guid? excludeProjectId = null);
    }
}
