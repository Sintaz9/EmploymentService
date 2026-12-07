using EmploymentService.Domain.Entities;
using EmploymentService.Services.Common;

namespace EmploymentService.Services.Resumes;

public interface IResumeService
{
    Task<IReadOnlyList<Resume>> GetByJobSeekerAsync(int jobSeekerId);
    Task<OperationResult<Resume>> SaveAsync(int jobSeekerId, ResumeInput input);
    Task<OperationResult> DeleteAsync(int jobSeekerId, int resumeId);
}
