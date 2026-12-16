using WebApplicationTest.Models;

namespace WebApplicationTest.Services.Interface
{
    public interface IAuthenticator
    {
        Task<AuthResult> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
    }
}
