using TaskTracker.Core.Entities;

namespace TaskTracker.Core.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName);
        Task<bool> UserNameExistsAsync(string userName);
    }
}
