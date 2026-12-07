using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Domain.Queries;
using Microsoft.EntityFrameworkCore;

namespace EmploymentService.Data.Repositories;

public class VacancyRepository : Repository<Vacancy>, IVacancyRepository
{
    public VacancyRepository(AppDbContext context) : base(context)
    {
    }

    // EF Core передаёт значения фильтров в SQL как параметры, поэтому SQL-инъекция невозможна
    public async Task<IReadOnlyList<Vacancy>> SearchPublishedAsync(VacancySearchCriteria criteria)
    {
        var query = Set.AsNoTracking()
            .Include(v => v.Employer)
            .Include(v => v.Category)
            .Where(v => v.Status == ModerationStatus.Published);

        if (!string.IsNullOrWhiteSpace(criteria.Text))
        {
            var text = criteria.Text.Trim();
            query = query.Where(v => v.Title.Contains(text)
                                     || v.Description.Contains(text)
                                     || (v.Requirements != null && v.Requirements.Contains(text))
                                     || v.Employer.CompanyName.Contains(text));
        }

        if (criteria.CategoryId is { } categoryId)
            query = query.Where(v => v.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(criteria.City))
        {
            var city = criteria.City.Trim();
            query = query.Where(v => v.City == city);
        }

        if (criteria.EmploymentType is { } type)
            query = query.Where(v => v.EmploymentType == type);

        return await query.OrderByDescending(v => v.CreatedAt).ToListAsync();
    }

    public async Task<IReadOnlyList<string>> GetPublishedCitiesAsync() =>
        await Set.Where(v => v.Status == ModerationStatus.Published)
            .Select(v => v.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
}
