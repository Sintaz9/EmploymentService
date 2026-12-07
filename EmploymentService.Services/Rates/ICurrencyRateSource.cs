using EmploymentService.Domain.Enums;

namespace EmploymentService.Services.Rates;

// Паттерн «Стратегия»: способ получения курсов валют можно заменить
// (например, на загрузку с сайта Нацбанка), не меняя код поиска вакансий
public interface ICurrencyRateSource
{
    Task<IReadOnlyDictionary<Currency, decimal>> GetRatesToBynAsync();
}
