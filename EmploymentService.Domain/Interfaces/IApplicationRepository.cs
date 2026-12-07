using EmploymentService.Domain.Entities;

namespace EmploymentService.Domain.Interfaces;

public interface IApplicationRepository : IRepository<JobApplication>
{
    Task<IReadOnlyList<JobApplication>> GetByJobSeekerAsync(int jobSeekerId);
    Task<JobApplication?> GetWithVacancyAsync(int id);
}
