using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public JobSeekerProfile? JobSeekerProfile { get; set; }
    public EmployerProfile? EmployerProfile { get; set; }
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
