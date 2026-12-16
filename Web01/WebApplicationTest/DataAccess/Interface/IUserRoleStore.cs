using WebApplicationTest.Models;

namespace WebApplicationTest.DataAccess.Interface
{
    public interface IUserRoleStore
    {
        Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task AddUserAsync(AppUser user, CancellationToken cancellationToken = default);
    }
}
