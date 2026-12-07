using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Domain.Queries;
using EmploymentService.Services.Rates;

namespace EmploymentService.Services.Vacancies;

public class VacancyService : IVacancyService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly ICurrencyRateSource _rateSource;

    public VacancyService(IUnitOfWorkFactory uowFactory, ICurrencyRateSource rateSource)
    {
        _uowFactory = uowFactory;
        _rateSource = rateSource;
    }

    public async Task<IReadOnlyList<VacancyListItem>> SearchAsync(VacancyFilter filter)
    {
        IReadOnlyList<Vacancy> vacancies;
        using (var uow = _uowFactory.Create())
        {
            vacancies = await uow.Vacancies.SearchPublishedAsync(
                new VacancySearchCriteria(filter.Text, filter.CategoryId, filter.City, filter.EmploymentType));
        }

        var rates = await _rateSource.GetRatesToBynAsync();
        IEnumerable<VacancyListItem> items = vacancies.Select(v => new VacancyListItem(v,
            CurrencyConverter.ToByn(v.SalaryFrom, v.Currency, rates),
            CurrencyConverter.ToByn(v.SalaryTo, v.Currency, rates)));

        // Зарплаты указаны в разных валютах, поэтому сравниваем после пересчёта в BYN
        if (filter.MinSalaryByn is { } minSalary)
            items = items.Where(i => i.MaxSalaryByn >= minSalary);

        items = filter.Sort == VacancySort.SalaryDesc
            ? items.OrderByDescending(i => i.MaxSalaryByn ?? -1).ThenByDescending(i => i.Vacancy.CreatedAt)
            : items.OrderByDescending(i => i.Vacancy.CreatedAt);

        return items.ToList();
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync()
    {
        using var uow = _uowFactory.Create();
        var categories = await uow.Categories.GetAllAsync();
        return categories.OrderBy(c => c.Id).ToList();
    }

    public async Task<IReadOnlyList<string>> GetCitiesAsync()
    {
        using var uow = _uowFactory.Create();
        return await uow.Vacancies.GetPublishedCitiesAsync();
    }
}
