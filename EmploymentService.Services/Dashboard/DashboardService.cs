using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Domain.Interfaces;

namespace EmploymentService.Services.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public DashboardService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<IReadOnlyList<DashboardStat>> GetStatsAsync(User user)
    {
        using var uow = _uowFactory.Create();
        var unread = await uow.Notifications.CountAsync(n => n.UserId == user.Id && !n.IsRead);

        return user.Role switch
        {
            UserRole.JobSeeker => new List<DashboardStat>
            {
                new("Открытых вакансий", await uow.Vacancies.CountAsync(v => v.Status == ModerationStatus.Published)),
                new("Моих резюме", await uow.Resumes.CountAsync(r => r.JobSeekerId == user.Id)),
                new("Активных откликов", await uow.Applications.CountAsync(a => a.JobSeekerId == user.Id
                    && a.Status != ApplicationStatus.Cancelled && a.Status != ApplicationStatus.Rejected)),
                new("Новых уведомлений", unread)
            },
            UserRole.Employer => new List<DashboardStat>
            {
                new("Опубликованных вакансий", await uow.Vacancies.CountAsync(v => v.EmployerId == user.Id
                    && v.Status == ModerationStatus.Published)),
                new("На модерации", await uow.Vacancies.CountAsync(v => v.EmployerId == user.Id
                    && v.Status == ModerationStatus.OnModeration)),
                new("Новых откликов", await uow.Applications.CountAsync(a => a.Vacancy.EmployerId == user.Id
                    && a.Status == ApplicationStatus.Sent)),
                new("Новых уведомлений", unread)
            },
            _ => new List<DashboardStat>
            {
                new("Заявок на верификацию", await uow.Employers.CountAsync(e => e.VerificationStatus == VerificationStatus.Pending)),
                new("Вакансий на модерации", await uow.Vacancies.CountAsync(v => v.Status == ModerationStatus.OnModeration)),
                new("Отзывов на модерации", await uow.Reviews.CountAsync(r => r.Status == ModerationStatus.OnModeration)),
                new("Новых жалоб", await uow.Complaints.CountAsync(c => c.Status == ComplaintStatus.New))
            }
        };
    }
}
