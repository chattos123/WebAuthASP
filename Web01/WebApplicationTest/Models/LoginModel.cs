namespace WebApplicationTest.Models;

public class LoginModel
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

public class RegisterModel
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public string? Role { get; set; }
}

public class AppUser
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public List<string> Roles { get; set; } = [];
}

public record AuthResult(
    bool IsAuthenticated,
    string? Username = null,
    IReadOnlyList<string>? Roles = null,
    string? FailureReason = null
);