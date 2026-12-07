using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class CurrencyRate
{
    public Currency Currency { get; set; }
    public decimal RateToByn { get; set; }
}
