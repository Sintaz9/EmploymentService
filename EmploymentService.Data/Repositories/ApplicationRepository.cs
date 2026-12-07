using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmploymentService.Data.Repositories;

public class ApplicationRepository : Repository<JobApplication>, IApplicationRepository
{
    public ApplicationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<JobApplication>> GetByJobSeekerAsync(int jobSeekerId) =>
        await Set.AsNoTracking()
            .Include(a => a.Vacancy).ThenInclude(v => v.Employer)
            .Include(a => a.Resume)
            .Where(a => a.JobSeekerId == jobSeekerId)
            .OrderByDescending(a => a.UpdatedAt)
            .ToListAsync();

    public Task<JobApplication?> GetWithVacancyAsync(int id) =>
        Set.Include(a => a.Vacancy).FirstOrDefaultAsync(a => a.Id == id);
}
