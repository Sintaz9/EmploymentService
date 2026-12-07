using EmploymentService.Domain.Enums;
using EmploymentService.Domain.Interfaces;

namespace EmploymentService.Services.Rates;

public class DatabaseCurrencyRateSource : ICurrencyRateSource
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public DatabaseCurrencyRateSource(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<IReadOnlyDictionary<Currency, decimal>> GetRatesToBynAsync()
    {
        using var uow = _uowFactory.Create();
        var rates = await uow.CurrencyRates.GetAllAsync();
        return rates.ToDictionary(r => r.Currency, r => r.RateToByn);
    }
}
