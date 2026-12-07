using EmploymentService.Domain.Entities;

namespace EmploymentService.Services.Auth;

public class AuthResult
{
    private AuthResult(bool success, string? error, User? user)
    {
        Success = success;
        Error = error;
        User = user;
    }

    public bool Success { get; }
    public string? Error { get; }
    public User? User { get; }

    public static AuthResult Ok(User user) => new(true, null, user);
    public static AuthResult Fail(string error) => new(false, error, null);
}
