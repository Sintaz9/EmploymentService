using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Queries;

namespace EmploymentService.Domain.Interfaces;

public interface IVacancyRepository : IRepository<Vacancy>
{
    Task<IReadOnlyList<Vacancy>> SearchPublishedAsync(VacancySearchCriteria criteria);
    Task<IReadOnlyList<string>> GetPublishedCitiesAsync();
}
