using EmploymentService.Domain.Entities;

namespace EmploymentService.Services.Vacancies;

// Вакансия вместе с зарплатой, пересчитанной в BYN
public record VacancyListItem(Vacancy Vacancy, decimal? SalaryFromByn, decimal? SalaryToByn)
{
    public decimal? MaxSalaryByn => SalaryToByn ?? SalaryFromByn;
}
