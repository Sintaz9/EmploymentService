using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmploymentService.Services.Auth;
using EmploymentService.UI.Navigation;

namespace EmploymentService.UI.ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private bool _isJobSeeker = true;

    [ObservableProperty]
    private bool _isEmployer;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _companyName = string.Empty;

    [ObservableProperty]
    private string _unp = string.Empty;

    [ObservableProperty]
    private string _city = string.Empty;

    [ObservableProperty]
    private string _phone = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    public RegisterViewModel(IAuthService authService, INavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        ErrorMessage = null;
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают.";
            return;
        }

        var result = IsEmployer
            ? await _authService.RegisterEmployerAsync(
                new EmployerRegistration(Email, Password, CompanyName, Unp, Phone, City))
            : await _authService.RegisterJobSeekerAsync(
                new JobSeekerRegistration(Email, Password, FirstName, LastName, Phone, City));

        if (!result.Success)
        {
            ErrorMessage = result.Error;
            return;
        }

        _navigation.NavigateTo<ShellViewModel>();
    }

    [RelayCommand]
    private void GoToLogin() => _navigation.NavigateTo<LoginViewModel>();
}
