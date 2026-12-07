using EmploymentService.Domain.Entities;

namespace EmploymentService.Services.Dashboard;

public interface IDashboardService
{
    Task<IReadOnlyList<DashboardStat>> GetStatsAsync(User user);
}
