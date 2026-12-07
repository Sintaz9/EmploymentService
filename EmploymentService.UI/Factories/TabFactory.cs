using EmploymentService.Domain.Enums;
using EmploymentService.UI.ViewModels.Tabs;
using Microsoft.Extensions.DependencyInjection;

namespace EmploymentService.UI.Factories;

// Паттерн «Фабрика»: набор вкладок главного окна зависит от роли пользователя
public class TabFactory : ITabFactory
{
    private readonly IServiceProvider _serviceProvider;

    public TabFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IReadOnlyList<TabViewModelBase> CreateTabs(UserRole role)
    {
        var home = _serviceProvider.GetRequiredService<HomeViewModel>();

        return role switch
        {
            UserRole.JobSeeker => new List<TabViewModelBase>
            {
                home,
                _serviceProvider.GetRequiredService<VacanciesViewModel>(),
                _serviceProvider.GetRequiredService<MyApplicationsViewModel>(),
                _serviceProvider.GetRequiredService<ResumesViewModel>(),
                new PlaceholderTabViewModel("Работодатели", "\uE779"),
                new PlaceholderTabViewModel("Уведомления", "\uEA8F"),
                new PlaceholderTabViewModel("Профиль", "\uE77B")
            },
            UserRole.Employer => new List<TabViewModelBase>
            {
                home,
                new PlaceholderTabViewModel("Мои вакансии", "\uE821"),
                new PlaceholderTabViewModel("Отклики", "\uE8BD"),
                new PlaceholderTabViewModel("Уведомления", "\uEA8F"),
                new PlaceholderTabViewModel("Профиль", "\uE77B")
            },
            UserRole.Admin => new List<TabViewModelBase>
            {
                home,
                new PlaceholderTabViewModel("Верификация", "\uE8D7"),
                new PlaceholderTabViewModel("Модерация", "\uE7EF"),
                new PlaceholderTabViewModel("Жалобы", "\uE7BA"),
                new PlaceholderTabViewModel("Пользователи", "\uE716"),
                new PlaceholderTabViewModel("Уведомления", "\uEA8F")
            },
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
        };
    }
}
