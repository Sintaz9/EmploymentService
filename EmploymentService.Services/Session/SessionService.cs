using EmploymentService.Domain.Entities;

namespace EmploymentService.Services.Session;

public class SessionService : ISessionService
{
    public User? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser != null;

    public void Start(User user) => CurrentUser = user;

    public void End() => CurrentUser = null;
}
