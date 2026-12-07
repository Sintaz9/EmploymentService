namespace EmploymentService.Services.Auth;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(string email, string password);
    Task<AuthResult> RegisterJobSeekerAsync(JobSeekerRegistration request);
    Task<AuthResult> RegisterEmployerAsync(EmployerRegistration request);
    void Logout();
}
