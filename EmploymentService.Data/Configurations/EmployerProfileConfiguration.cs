using EmploymentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmploymentService.Data.Configurations;

public class EmployerProfileConfiguration : IEntityTypeConfiguration<EmployerProfile>
{
    public void Configure(EntityTypeBuilder<EmployerProfile> builder)
    {
        builder.HasKey(p => p.UserId);
        builder.Property(p => p.CompanyName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Unp).HasMaxLength(9).IsRequired();
        builder.HasIndex(p => p.Unp).IsUnique();
        builder.Property(p => p.City).HasMaxLength(100);
        builder.Property(p => p.Phone).HasMaxLength(30);
        builder.Property(p => p.Website).HasMaxLength(200);
        builder.Property(p => p.VerificationComment).HasMaxLength(500);
    }
}
