using EmploymentService.Domain.Enums;

namespace EmploymentService.Domain.Entities;

public class Review
{
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public int TargetUserId { get; set; }
    public int? ApplicationId { get; set; }
    public ReviewDirection Direction { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; } = string.Empty;
    public ModerationStatus Status { get; set; } = ModerationStatus.OnModeration;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public User Author { get; set; } = null!;
    public User TargetUser { get; set; } = null!;
    public JobApplication? Application { get; set; }
}
