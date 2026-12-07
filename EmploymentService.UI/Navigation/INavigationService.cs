using System.ComponentModel;

namespace EmploymentService.UI.Navigation;

public interface INavigationService : INotifyPropertyChanged
{
    object? CurrentViewModel { get; }
    void NavigateTo<TViewModel>() where TViewModel : class;
}
