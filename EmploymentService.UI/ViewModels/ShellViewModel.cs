using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Auth;
using EmploymentService.Services.Session;
using EmploymentService.UI.Factories;
using EmploymentService.UI.Navigation;
using EmploymentService.UI.ViewModels.Tabs;

namespace EmploymentService.UI.ViewModels;

public partial class ShellViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private TabViewModelBase? _selectedTab;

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
    }

    public ObservableCollection<TabViewModelBase> Tabs { get; }
    public string UserDisplayName { get; }
    public string RoleName { get; }

    async partial void OnSelectedTabChanged(TabViewModelBase? value)
    {
        if (value != null)
            await value.LoadAsync();
    }

    [RelayCommand]
    private void Logout()
    {
        _authService.Logout();
        _navigation.NavigateTo<LoginViewModel>();
    }
}
