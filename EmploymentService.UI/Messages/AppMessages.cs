namespace EmploymentService.UI.Messages;

// Сообщения передаются через WeakReferenceMessenger (паттерн «Наблюдатель»):
// отправитель не знает, кто их получит

public record ToastMessage(string Text, bool IsError = false);

public record SwitchTabMessage(Type TabViewModelType);
