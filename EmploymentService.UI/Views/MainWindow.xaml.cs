using System.Windows;
using EmploymentService.UI.ViewModels;

namespace EmploymentService.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
