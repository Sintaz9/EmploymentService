using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmploymentService.Services.Applications;
using EmploymentService.Services.Session;
using EmploymentService.UI.Dialogs;
using EmploymentService.UI.Messages;
using EmploymentService.UI.ViewModels.Items;

namespace EmploymentService.UI.ViewModels.Tabs;

public enum ApplicationsFilter
{
    All,
    Active,
    Archive
}

public partial class MyApplicationsViewModel : TabViewModelBase
{
    private readonly ISessionService _session;
    private readonly IApplicationService _applicationService;
    private readonly IDialogService _dialogs;
    private List<ApplicationItemViewModel> _all = new();

    [ObservableProperty]
    private ApplicationsFilter _filter = ApplicationsFilter.Active;

    [ObservableProperty]
    private int _allCount;

    [ObservableProperty]
    private int _activeCount;

    [ObservableProperty]
    private int _archiveCount;

    [ObservableProperty]
    private bool _isLoading;

    public MyApplicationsViewModel(ISessionService session, IApplicationService applicationService,
        IDialogService dialogs)
        : base("Мои отклики", "\uE724")
    {
        _session = session;
        _applicationService = applicationService;
        _dialogs = dialogs;
    }

    public ObservableCollection<ApplicationItemViewModel> Applications { get; } = new();

    public override async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var applications = await _applicationService.GetByJobSeekerAsync(_session.CurrentUser!.Id);
            _all = applications.Select(a => new ApplicationItemViewModel(a)).ToList();
            AllCount = _all.Count;
            ActiveCount = _all.Count(a => a.IsActive);
            ArchiveCount = AllCount - ActiveCount;
            ApplyFilter();
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnFilterChanged(ApplicationsFilter value) => ApplyFilter();

    private void ApplyFilter()
    {
        Applications.Clear();
        foreach (var item in _all.Where(a => Filter switch
                 {
                     ApplicationsFilter.Active => a.IsActive,
                     ApplicationsFilter.Archive => !a.IsActive,
                     _ => true
                 }))
            Applications.Add(item);
    }

    [RelayCommand]
    private async Task CancelApplicationAsync(ApplicationItemViewModel? item)
    {
        if (item == null)
            return;

        var confirmed = await _dialogs.ConfirmAsync("Отменить отклик?",
            $"Отклик на вакансию «{item.VacancyTitle}» будет отменён. Работодатель получит уведомление.",
            "Отменить отклик", isDanger: true);
        if (!confirmed)
            return;

        var result = await _applicationService.CancelAsync(_session.CurrentUser!.Id, item.Id);
        WeakReferenceMessenger.Default.Send(result.Success
            ? new ToastMessage("Отклик отменён")
            : new ToastMessage(result.Error!, IsError: true));
        await LoadAsync();
    }

    [RelayCommand]
    private void GoToVacancies() => WeakReferenceMessenger.Default.Send(new SwitchTabMessage(typeof(VacanciesViewModel)));
}
