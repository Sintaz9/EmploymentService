using EmploymentService.Domain.Enums;

namespace EmploymentService.Services.Applications.States;

// Паттерн «Состояние»: каждое состояние отклика само знает, в какие состояния из него можно перейти
public abstract class ApplicationState
{
    public abstract ApplicationStatus Status { get; }

    // Активный отклик ещё ждёт решения, завершённый попадает в архив
    public virtual bool IsActive => true;

    public bool CanCancel => CanMoveTo(ApplicationStatus.Cancelled);

    protected abstract IReadOnlyCollection<ApplicationStatus> NextStatuses { get; }

    public bool CanMoveTo(ApplicationStatus target) => NextStatuses.Contains(target);

    public static ApplicationState For(ApplicationStatus status) => status switch
    {
        ApplicationStatus.Sent => new SentState(),
        ApplicationStatus.Viewed => new ViewedState(),
        ApplicationStatus.Invited => new InvitedState(),
        ApplicationStatus.Rejected => new FinalState(ApplicationStatus.Rejected),
        ApplicationStatus.Accepted => new FinalState(ApplicationStatus.Accepted),
        ApplicationStatus.Cancelled => new FinalState(ApplicationStatus.Cancelled),
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}

public class SentState : ApplicationState
{
    public override ApplicationStatus Status => ApplicationStatus.Sent;

    protected override IReadOnlyCollection<ApplicationStatus> NextStatuses { get; } = new[]
    {
        ApplicationStatus.Viewed, ApplicationStatus.Invited, ApplicationStatus.Rejected, ApplicationStatus.Cancelled
    };
}

public class ViewedState : ApplicationState
{
    public override ApplicationStatus Status => ApplicationStatus.Viewed;

    protected override IReadOnlyCollection<ApplicationStatus> NextStatuses { get; } = new[]
    {
        ApplicationStatus.Invited, ApplicationStatus.Rejected, ApplicationStatus.Cancelled
    };
}

public class InvitedState : ApplicationState
{
    public override ApplicationStatus Status => ApplicationStatus.Invited;

    protected override IReadOnlyCollection<ApplicationStatus> NextStatuses { get; } = new[]
    {
        ApplicationStatus.Accepted, ApplicationStatus.Rejected, ApplicationStatus.Cancelled
    };
}

// «Отклонён», «Принят» и «Отменён» — конечные состояния, из них переходов нет
public class FinalState : ApplicationState
{
    public FinalState(ApplicationStatus status)
    {
        Status = status;
    }

    public override ApplicationStatus Status { get; }
    public override bool IsActive => false;
    protected override IReadOnlyCollection<ApplicationStatus> NextStatuses { get; } = Array.Empty<ApplicationStatus>();
}
