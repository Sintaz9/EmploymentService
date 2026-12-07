using CommunityToolkit.Mvvm.ComponentModel;

namespace EmploymentService.UI.Dialogs;

// Диалог рисуется поверх окна (см. MainWindow.xaml), а не стандартным MessageBox
public partial class DialogService : ObservableObject, IDialogService
{
    [ObservableProperty]
    private ConfirmDialogViewModel? _currentDialog;

    public async Task<bool> ConfirmAsync(string title, string message, string confirmText = "Да", bool isDanger = false)
    {
        var dialog = new ConfirmDialogViewModel(title, message, confirmText, isDanger);
        CurrentDialog = dialog;
        try
        {
            return await dialog.Result;
        }
        finally
        {
            CurrentDialog = null;
        }
    }
}
