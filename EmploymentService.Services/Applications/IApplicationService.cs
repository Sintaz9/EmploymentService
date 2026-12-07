using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Common;

namespace EmploymentService.Services.Applications;

public interface IApplicationService
{
    Task<IReadOnlyList<JobApplication>> GetByJobSeekerAsync(int jobSeekerId);

    // Статус последнего отклика соискателя по каждой вакансии
    Task<IReadOnlyDictionary<int, ApplicationStatus>> GetStatusesByVacancyAsync(int jobSeekerId);

    Task<OperationResult> ApplyAsync(int jobSeekerId, int vacancyId, int resumeId, string? coverLetter);
    Task<OperationResult> CancelAsync(int jobSeekerId, int applicationId);
}
