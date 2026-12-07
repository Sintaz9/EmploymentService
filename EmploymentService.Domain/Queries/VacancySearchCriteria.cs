using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Queries;

// Условия, которые фильтруются на стороне БД (зарплата пересчитывается в BYN уже в сервисе)
public record VacancySearchCriteria(
    string? Text = null,
    int? CategoryId = null,
    string? City = null,
    EmploymentType? EmploymentType = null);
