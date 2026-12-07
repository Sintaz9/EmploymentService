namespace EmploymentService.Domain.Entities;

public class JobSeekerProfile
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? City { get; set; }
    public DateTime? BirthDate { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

    public string FullName => $"{LastName} {FirstName}".Trim();
}
