using Microsoft.AspNetCore.Identity;
using WebApplicationTest.DataAccess.Interface;
using WebApplicationTest.Models;
using WebApplicationTest.Services.Interface;

namespace WebApplicationTest.Services
{
    public class DatabaseAuthenticator(IUserRoleStore userStore, IPasswordHasher<AppUser> passwordHasher) : IAuthenticator
    {
        private readonly IUserRoleStore _userStore = userStore;
        private readonly IPasswordHasher<AppUser> _passwordHasher = passwordHasher;

        //public DatabaseAuthenticator(IUserRoleStore userStore, IPasswordHasher<AppUser> passwordHasher)
        //{
        //    _userStore = userStore;
        //    _passwordHasher = passwordHasher;
        //}

        public async Task<AuthResult> AuthenticateAsync(
            string username,
            string password,
            CancellationToken cancellationToken = default)
        {
            var user = await _userStore.FindByUsernameAsync(username, cancellationToken);
            if (user is null)
            {
                return new AuthResult(false, FailureReason: "Invalid credentials.");
            }

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verification == PasswordVerificationResult.Failed)
            {
                return new AuthResult(false, FailureReason: "Invalid credentials.");
            }

            return new AuthResult(
                IsAuthenticated: true,
                Username: user.Username,
                Roles: user.Roles
            );
        }
    }
}
