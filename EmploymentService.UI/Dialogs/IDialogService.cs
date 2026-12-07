namespace EmploymentService.UI.Dialogs;

public interface IDialogService
{
    Task<bool> ConfirmAsync(string title, string message, string confirmText = "Да", bool isDanger = false);
}
