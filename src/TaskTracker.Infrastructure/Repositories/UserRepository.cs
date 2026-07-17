using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Interfaces;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await DbSet.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            return await DbSet.AsNoTracking().AnyAsync(u => u.UserName == userName);
        }
    }
}
