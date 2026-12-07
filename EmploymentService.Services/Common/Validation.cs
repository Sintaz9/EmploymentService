namespace EmploymentService.Services.Common;

internal static class Validation
{
    public static string? Required(string? value, string fieldName) =>
        string.IsNullOrWhiteSpace(value) ? $"Заполните поле «{fieldName}»." : null;

    public static string? MaxLength(string? value, int maxLength, string fieldName) =>
        value != null && value.Trim().Length > maxLength
            ? $"Поле «{fieldName}» не должно превышать {maxLength} символов."
            : null;

    public static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
