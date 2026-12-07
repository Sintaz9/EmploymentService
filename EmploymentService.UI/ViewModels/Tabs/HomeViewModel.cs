using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Dashboard;
using EmploymentService.Services.Session;
using EmploymentService.UI.Messages;

namespace EmploymentService.UI.ViewModels.Tabs;

public partial class HomeViewModel : TabViewModelBase
{
    private readonly ISessionService _session;
    private readonly IDashboardService _dashboardService;

    [ObservableProperty]
    private string? _warningMessage;

    public HomeViewModel(ISessionService session, IDashboardService dashboardService)
        : base("Главная", "\uE80F")
    {
        _session = session;
        _dashboardService = dashboardService;

        var user = session.CurrentUser!;
        IsJobSeeker = user.Role == UserRole.JobSeeker;
        Greeting = user.Role switch
        {
            UserRole.JobSeeker => $"Здравствуйте, {user.JobSeekerProfile?.FirstName}!",
            UserRole.Employer => $"Здравствуйте, {user.EmployerProfile?.CompanyName}!",
            _ => "Панель администратора"
        };

        if (user.EmployerProfile is { } employer)
        {
            WarningMessage = employer.VerificationStatus switch
            {
                VerificationStatus.Pending => "Ваша организация ожидает проверки администратором. Публикация вакансий станет доступна после верификации.",
                VerificationStatus.Rejected => $"Верификация отклонена. {employer.VerificationComment}",
                _ => null
            };
        }
    }

    public string Greeting { get; }
    public bool IsJobSeeker { get; }

    public ObservableCollection<DashboardStat> Stats { get; } = new();

    public override async Task LoadAsync()
    {
        var stats = await _dashboardService.GetStatsAsync(_session.CurrentUser!);
        Stats.Clear();
        foreach (var stat in stats)
            Stats.Add(stat);
    }

    [RelayCommand]
    private void OpenTab(string tabName)
    {
        var type = tabName switch
        {
            "Vacancies" => typeof(VacanciesViewModel),
            "Applications" => typeof(MyApplicationsViewModel),
            "Resumes" => typeof(ResumesViewModel),
            _ => null
        };
        if (type != null)
            WeakReferenceMessenger.Default.Send(new SwitchTabMessage(type));
    }
}
