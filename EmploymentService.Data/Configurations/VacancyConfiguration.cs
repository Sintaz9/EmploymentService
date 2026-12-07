using EmploymentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmploymentService.Data.Configurations;

public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.Property(v => v.Title).HasMaxLength(200).IsRequired();
        builder.Property(v => v.Description).IsRequired();
        builder.Property(v => v.City).HasMaxLength(100).IsRequired();
        builder.Property(v => v.SalaryFrom).HasPrecision(18, 2);
        builder.Property(v => v.SalaryTo).HasPrecision(18, 2);
        builder.Property(v => v.ModerationComment).HasMaxLength(500);

        builder.HasOne(v => v.Employer)
            .WithMany(e => e.Vacancies)
            .HasForeignKey(v => v.EmployerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(v => v.Category)
            .WithMany(c => c.Vacancies)
            .HasForeignKey(v => v.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
