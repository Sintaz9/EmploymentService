using EmploymentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmploymentService.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();

        builder.HasData(
            new Category { Id = 1, Name = "IT и телекоммуникации" },
            new Category { Id = 2, Name = "Продажи" },
            new Category { Id = 3, Name = "Бухгалтерия и финансы" },
            new Category { Id = 4, Name = "Производство" },
            new Category { Id = 5, Name = "Транспорт и логистика" },
            new Category { Id = 6, Name = "Образование" },
            new Category { Id = 7, Name = "Медицина" },
            new Category { Id = 8, Name = "Строительство" },
            new Category { Id = 9, Name = "Маркетинг и реклама" },
            new Category { Id = 10, Name = "Другое" });
    }
}
