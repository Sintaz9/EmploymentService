using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class EmployerProfile
{
    public int UserId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Unp { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? City { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
    public string? VerificationComment { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
}
