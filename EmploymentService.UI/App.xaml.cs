using System.Windows;
using System.Windows.Threading;
using EmploymentService.Data;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Services.Applications;
using EmploymentService.Services.Auth;
using EmploymentService.Services.Dashboard;
using EmploymentService.Services.Rates;
using EmploymentService.Services.Resumes;
using EmploymentService.Services.Security;
using EmploymentService.Services.Seeding;
using EmploymentService.Services.Session;
using EmploymentService.Services.Vacancies;
using EmploymentService.UI.Dialogs;
using EmploymentService.UI.Factories;
using EmploymentService.UI.Navigation;
using EmploymentService.UI.ViewModels;
using EmploymentService.UI.ViewModels.Tabs;
using EmploymentService.UI.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmploymentService.UI;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        _services = ConfigureServices(configuration);

        var mainWindow = _services.GetRequiredService<MainWindow>();
        MainWindow = mainWindow;
        mainWindow.Show();

        try
        {
            await _services.GetRequiredService<IDatabaseInitializer>().MigrateAsync();
            await _services.GetRequiredService<IDataSeeder>().SeedAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось подключиться к базе данных.\n\n{ex.Message}",
                "Служба занятости", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        _services.GetRequiredService<INavigationService>().NavigateTo<LoginViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }

    private static ServiceProvider ConfigureServices(IConfiguration configuration)
    {
        var services = new ServiceCollection();

        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));
        services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ISessionService, SessionService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<IDashboardService, DashboardService>();
        services.AddSingleton<IDataSeeder, DataSeeder>();
        services.AddSingleton<ICurrencyRateSource, DatabaseCurrencyRateSource>();
        services.AddSingleton<IVacancyService, VacancyService>();
        services.AddSingleton<IResumeService, ResumeService>();
        services.AddSingleton<IApplicationService, ApplicationService>();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<ITabFactory, TabFactory>();
        services.AddSingleton<DialogService>();
        services.AddSingleton<IDialogService>(sp => sp.GetRequiredService<DialogService>());

        services.AddSingleton<MainViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<ShellViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<VacanciesViewModel>();
        services.AddTransient<MyApplicationsViewModel>();
        services.AddTransient<ResumesViewModel>();

        services.AddSingleton<MainWindow>();

        return services.BuildServiceProvider();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Произошла ошибка: {e.Exception.Message}",
            "Служба занятости", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
