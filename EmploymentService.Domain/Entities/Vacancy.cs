using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class Vacancy
{
    public int Id { get; set; }
    public int EmployerId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Requirements { get; set; }
    public string City { get; set; } = string.Empty;
    public EmploymentType EmploymentType { get; set; }
    public decimal? SalaryFrom { get; set; }
    public decimal? SalaryTo { get; set; }
    public Currency Currency { get; set; } = Currency.BYN;
    public ModerationStatus Status { get; set; } = ModerationStatus.OnModeration;
    public string? ModerationComment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public EmployerProfile Employer { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
