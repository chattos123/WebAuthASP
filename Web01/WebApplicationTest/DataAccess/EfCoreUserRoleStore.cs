using Microsoft.EntityFrameworkCore;
using WebApplicationTest.Models;
using WebApplicationTest.DataAccess.Interface;

namespace WebApplicationTest.DataAccess
{
    public class EfCoreUserRoleStore(AppDbContext dbContext) : IUserRoleStore
    {
        public async Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var normalized = username.Trim().ToLowerInvariant();
            return await dbContext.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == normalized, cancellationToken);
        }

        public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var normalized = username.Trim().ToLowerInvariant();
            return await dbContext.Users
                .AnyAsync(u => u.Username.ToLower() == normalized, cancellationToken);
        }

        public async Task AddUserAsync(AppUser user, CancellationToken cancellationToken = default)
        {
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
