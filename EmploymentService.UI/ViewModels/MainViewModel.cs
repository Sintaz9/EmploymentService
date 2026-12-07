using EmploymentService.UI.Navigation;

namespace EmploymentService.UI.ViewModels;

public class MainViewModel
{
    public MainViewModel(INavigationService navigation)
    {
        Navigation = navigation;
    }

    public INavigationService Navigation { get; }
}
