using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmploymentService.Data.Configurations;

public class CurrencyRateConfiguration : IEntityTypeConfiguration<CurrencyRate>
{
    public void Configure(EntityTypeBuilder<CurrencyRate> builder)
    {
        builder.HasKey(r => r.Currency);
        builder.Property(r => r.RateToByn).HasPrecision(18, 4);

        builder.HasData(
            new CurrencyRate { Currency = Currency.BYN, RateToByn = 1m },
            new CurrencyRate { Currency = Currency.RUB, RateToByn = 0.0330m },
            new CurrencyRate { Currency = Currency.USD, RateToByn = 3.0000m },
            new CurrencyRate { Currency = Currency.EUR, RateToByn = 3.4500m });
    }
}
