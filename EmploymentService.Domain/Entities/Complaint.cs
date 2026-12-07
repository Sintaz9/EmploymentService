using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class Complaint
{
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public int TargetUserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public ComplaintStatus Status { get; set; } = ComplaintStatus.New;
    public string? AdminResponse { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ResolvedAt { get; set; }

    public User Author { get; set; } = null!;
    public User TargetUser { get; set; } = null!;
}
