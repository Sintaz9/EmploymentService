using EmploymentService.Domain.Enums;

namespace EmploymentService.Services.Vacancies;

public enum VacancySort
{
    Newest,
    SalaryDesc
}

public record VacancyFilter(
    string? Text = null,
    int? CategoryId = null,
    string? City = null,
    EmploymentType? EmploymentType = null,
    decimal? MinSalaryByn = null,
    VacancySort Sort = VacancySort.Newest);
