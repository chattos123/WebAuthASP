using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using WebApplicationTest.DataAccess.Interface;
using WebApplicationTest.Models;
using WebApplicationTest.Services.Interface;

namespace WebApplicationTest.Services
{
    public class AuthService(
        IAuthenticator authenticator,
        IUserRoleStore userRoleStore,
        IPasswordHasher<AppUser> passwordHasher,
        IConfiguration configuration)
    {
        public async Task<(bool Success, string? Error)> RegisterAsync(
            RegisterModel model,
            CancellationToken cancellationToken = default)
        {
            var username = model.Username.Trim();
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(model.Password))
            {
                return (false, "Username and password are required.");
            }

            if (await userRoleStore.ExistsByUsernameAsync(username, cancellationToken))
            {
                return (false, "Username is already taken.");
            }

            var user = new AppUser
            {
                Username = username,
                PasswordHash = string.Empty,
                Roles = [string.IsNullOrWhiteSpace(model.Role) ? "User" : model.Role.Trim()]
            };

            user.PasswordHash = passwordHasher.HashPassword(user, model.Password);

            await userRoleStore.AddUserAsync(user, cancellationToken);
            return (true, null);
        }

        public async Task<(bool Success, string? Token, string? Error)> LoginAsync(
            LoginModel model,
            CancellationToken cancellationToken = default)
        {
            AuthResult authResult = await authenticator.AuthenticateAsync(model.Username, model.Password, cancellationToken);
            if (!authResult.IsAuthenticated || string.IsNullOrWhiteSpace(authResult.Username))
            {
                return (false, null, authResult.FailureReason ?? "Invalid credentials.");
            }

            // Fetch the user so we have their Id (or fall back to username/roles if needed)
            var user = await userRoleStore.FindByUsernameAsync(authResult.Username, cancellationToken);
            var roles = authResult.Roles ?? user?.Roles ?? [];

            var token = GenerateJwtToken(
                userId: user?.Id.ToString() ?? "0",
                username: authResult.Username,
                roles: roles);

            return (true, token, null);
        }

        private string GenerateJwtToken(string userId, string username, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId),
                new(ClaimTypes.Name, username)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}