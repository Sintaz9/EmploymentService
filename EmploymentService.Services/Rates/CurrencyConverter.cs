using EmploymentService.Domain.Enums;

namespace EmploymentService.Services.Rates;

public static class CurrencyConverter
{
    public static decimal? ToByn(decimal? amount, Currency currency,
        IReadOnlyDictionary<Currency, decimal> rates)
    {
        if (amount is not { } value)
            return null;
        return rates.TryGetValue(currency, out var rate) ? Math.Round(value * rate, 2) : null;
    }
}
