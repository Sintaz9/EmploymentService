using EmploymentService.Domain.Entities;

namespace EmploymentService.Services.Session;

public interface ISessionService
{
    User? CurrentUser { get; }
    bool IsAuthenticated { get; }
    void Start(User user);
    void End();
}
