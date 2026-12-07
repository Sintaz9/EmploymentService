using EmploymentService.UI.Dialogs;
using EmploymentService.UI.Navigation;

namespace EmploymentService.UI.ViewModels;

public class MainViewModel
{
    public MainViewModel(INavigationService navigation, DialogService dialogs)
    {
        Navigation = navigation;
        Dialogs = dialogs;
    }

    public INavigationService Navigation { get; }
    public DialogService Dialogs { get; }
}
