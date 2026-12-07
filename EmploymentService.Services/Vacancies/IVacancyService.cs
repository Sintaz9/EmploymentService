using EmploymentService.Domain.Entities;

namespace EmploymentService.Services.Vacancies;

public interface IVacancyService
{
    Task<IReadOnlyList<VacancyListItem>> SearchAsync(VacancyFilter filter);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
    Task<IReadOnlyList<string>> GetCitiesAsync();
}
