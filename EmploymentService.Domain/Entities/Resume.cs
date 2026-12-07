using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class Resume
{
    public int Id { get; set; }
    public int JobSeekerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? About { get; set; }
    public string? Experience { get; set; }
    public string? Education { get; set; }
    public string? Skills { get; set; }
    public decimal? DesiredSalary { get; set; }
    public Currency Currency { get; set; } = Currency.BYN;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public JobSeekerProfile JobSeeker { get; set; } = null!;
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
