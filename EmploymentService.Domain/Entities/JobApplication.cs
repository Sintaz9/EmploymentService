using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class JobApplication
{
    public int Id { get; set; }
    public int VacancyId { get; set; }
    public int ResumeId { get; set; }
    public int JobSeekerId { get; set; }
    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Sent;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public Vacancy Vacancy { get; set; } = null!;
    public Resume Resume { get; set; } = null!;
    public JobSeekerProfile JobSeeker { get; set; } = null!;
}
