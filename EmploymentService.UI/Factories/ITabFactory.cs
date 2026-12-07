using EmploymentService.Domain.Enums;
using EmploymentService.UI.ViewModels.Tabs;

namespace EmploymentService.UI.Factories;

public interface ITabFactory
{
    IReadOnlyList<TabViewModelBase> CreateTabs(UserRole role);
}
