using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Auth;
using EmploymentService.Services.Session;
using EmploymentService.UI.Factories;
using EmploymentService.UI.Messages;
using EmploymentService.UI.Navigation;
using EmploymentService.UI.ViewModels.Tabs;

namespace EmploymentService.UI.ViewModels;

public partial class ShellViewModel : ObservableObject, IRecipient<ToastMessage>, IRecipient<SwitchTabMessage>
{
    private static readonly TimeSpan ToastDuration = TimeSpan.FromSeconds(3);

    private readonly IAuthService _authService;
    private readonly INavigationService _navigation;
    private CancellationTokenSource? _toastCts;

    [ObservableProperty]
    private TabViewModelBase? _selectedTab;

    [ObservableProperty]
    private ToastMessage? _toast;

    public ShellViewModel(ISessionService session, IAuthService authService, ITabFactory tabFactory,
        INavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;

        var user = session.CurrentUser ?? throw new InvalidOperationException("Пользователь не авторизован.");
        UserDisplayName = user.Role switch
        {
            UserRole.JobSeeker => user.JobSeekerProfile?.FullName ?? user.Email,
            UserRole.Employer => user.EmployerProfile?.CompanyName ?? user.Email,
            _ => "Администратор"
        };
        RoleName = user.Role switch
        {
            UserRole.JobSeeker => "Соискатель",
            UserRole.Employer => "Работодатель",
            _ => "Администратор"
        };

        Tabs = new ObservableCollection<TabViewModelBase>(tabFactory.CreateTabs(user.Role));
        SelectedTab = Tabs.FirstOrDefault();

        WeakReferenceMessenger.Default.RegisterAll(this);
    }

    public ObservableCollection<TabViewModelBase> Tabs { get; }
    public string UserDisplayName { get; }
    public string RoleName { get; }

    async partial void OnSelectedTabChanged(TabViewModelBase? value)
    {
        if (value != null)
            await value.LoadAsync();
    }

    public async void Receive(ToastMessage message)
    {
        _toastCts?.Cancel();
        var cts = _toastCts = new CancellationTokenSource();
        Toast = message;
        try
        {
            await Task.Delay(ToastDuration, cts.Token);
            Toast = null;
        }
        catch (TaskCanceledException)
        {
            // Показано новое уведомление — старое скрывать не нужно
        }
    }

    public void Receive(SwitchTabMessage message)
    {
        var tab = Tabs.FirstOrDefault(t => t.GetType() == message.TabViewModelType);
        if (tab != null)
            SelectedTab = tab;
    }

    [RelayCommand]
    private void HideToast() => Toast = null;

    [RelayCommand]
    private void Logout()
    {
        WeakReferenceMessenger.Default.UnregisterAll(this);
        _authService.Logout();
        _navigation.NavigateTo<LoginViewModel>();
    }
}
