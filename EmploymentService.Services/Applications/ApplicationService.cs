using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Services.Applications.States;
using EmploymentService.Services.Common;

namespace EmploymentService.Services.Applications;

public class ApplicationService : IApplicationService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public ApplicationService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<IReadOnlyList<JobApplication>> GetByJobSeekerAsync(int jobSeekerId)
    {
        using var uow = _uowFactory.Create();
        return await uow.Applications.GetByJobSeekerAsync(jobSeekerId);
    }

    public async Task<IReadOnlyDictionary<int, ApplicationStatus>> GetStatusesByVacancyAsync(int jobSeekerId)
    {
        using var uow = _uowFactory.Create();
        var applications = await uow.Applications.FindAsync(a => a.JobSeekerId == jobSeekerId);
        return applications
            .GroupBy(a => a.VacancyId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.CreatedAt).First().Status);
    }

    public async Task<OperationResult> ApplyAsync(int jobSeekerId, int vacancyId, int resumeId, string? coverLetter)
    {
        var error = Validation.MaxLength(coverLetter, 2000, "Сопроводительное письмо");
        if (error != null)
            return OperationResult.Fail(error);

        using var uow = _uowFactory.Create();

        var vacancy = await uow.Vacancies.GetByIdAsync(vacancyId);
        if (vacancy == null || vacancy.Status != ModerationStatus.Published)
            return OperationResult.Fail("Вакансия не найдена или снята с публикации.");

        var resume = await uow.Resumes.GetByIdAsync(resumeId);
        if (resume == null || resume.JobSeekerId != jobSeekerId)
            return OperationResult.Fail("Выберите своё резюме.");

        // Повторный отклик возможен только если предыдущий был отменён самим соискателем
        if (await uow.Applications.AnyAsync(a => a.JobSeekerId == jobSeekerId && a.VacancyId == vacancyId
                                                 && a.Status != ApplicationStatus.Cancelled))
            return OperationResult.Fail("Вы уже откликались на эту вакансию.");

        await uow.Applications.AddAsync(new JobApplication
        {
            JobSeekerId = jobSeekerId,
            VacancyId = vacancyId,
            ResumeId = resumeId,
            CoverLetter = Validation.TrimToNull(coverLetter)
        });
        await uow.Notifications.AddAsync(new Notification
        {
            UserId = vacancy.EmployerId,
            Title = "Новый отклик",
            Message = $"На вакансию «{vacancy.Title}» поступил отклик с резюме «{resume.Title}»."
        });

        // Отклик и уведомление сохраняются одной транзакцией
        await uow.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> CancelAsync(int jobSeekerId, int applicationId)
    {
        using var uow = _uowFactory.Create();
        var application = await uow.Applications.GetWithVacancyAsync(applicationId);
        if (application == null || application.JobSeekerId != jobSeekerId)
            return OperationResult.Fail("Отклик не найден.");

        if (!ApplicationState.For(application.Status).CanCancel)
            return OperationResult.Fail("Этот отклик уже нельзя отменить.");

        application.Status = ApplicationStatus.Cancelled;
        application.UpdatedAt = DateTime.Now;
        await uow.Notifications.AddAsync(new Notification
        {
            UserId = application.Vacancy.EmployerId,
            Title = "Отклик отменён",
            Message = $"Соискатель отменил отклик на вакансию «{application.Vacancy.Title}»."
        });

        await uow.SaveChangesAsync();
        return OperationResult.Ok();
    }
}
