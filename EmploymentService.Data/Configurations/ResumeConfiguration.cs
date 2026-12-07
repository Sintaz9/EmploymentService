using EmploymentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmploymentService.Data.Configurations;

public class ResumeConfiguration : IEntityTypeConfiguration<Resume>
{
    public void Configure(EntityTypeBuilder<Resume> builder)
    {
        builder.Property(r => r.Title).HasMaxLength(200).IsRequired();
        builder.Property(r => r.DesiredSalary).HasPrecision(18, 2);

        builder.HasOne(r => r.JobSeeker)
            .WithMany(j => j.Resumes)
            .HasForeignKey(r => r.JobSeekerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
