using Microsoft.AspNetCore.Identity;
using WebApplicationTest.DataAccess.Interface;
using WebApplicationTest.Models;

namespace WebApplicationTest.DataAccess
{
    public class InMemoryUserRoleStore : IUserRoleStore
    {
        private readonly Dictionary<string, AppUser> _usersByUsername;

        public InMemoryUserRoleStore(IPasswordHasher<AppUser> passwordHasher)
        {
            var adminUser = new AppUser
            {
                Id = 1,
                Username = "admin",
                PasswordHash = string.Empty,
                Roles = ["Administrator"]
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "password123");

            _usersByUsername = new Dictionary<string, AppUser>(StringComparer.OrdinalIgnoreCase)
            {
                [adminUser.Username.Trim()] = adminUser
            };
        }

        public Task<AppUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Task.FromResult<AppUser?>(null);
            }

            _usersByUsername.TryGetValue(username.Trim(), out var user);
            return Task.FromResult(user);
        }

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Task.FromResult(false);
            }

            bool exists = _usersByUsername.ContainsKey(username.Trim());
            return Task.FromResult(exists);
        }

        public Task AddUserAsync(AppUser user, CancellationToken cancellationToken = default)
        {
            var normalizedUsername = user.Username.Trim();

            if (string.IsNullOrWhiteSpace(normalizedUsername))
            {
                throw new ArgumentException("Username is required.", nameof(user));
            }

            if (_usersByUsername.ContainsKey(normalizedUsername))
            {
                throw new InvalidOperationException("User already exists.");
            }

            user.Username = normalizedUsername;
            _usersByUsername[normalizedUsername] = user;
            return Task.CompletedTask;
        }
    }
}