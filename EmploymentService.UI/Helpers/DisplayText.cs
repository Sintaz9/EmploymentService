using System.Globalization;
using EmploymentService.Domain.Enums;

namespace EmploymentService.UI.Helpers;

// Русские подписи для перечислений и форматирование значений в интерфейсе
public static class DisplayText
{
    private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

    public static string Of(EmploymentType type) => type switch
    {
        EmploymentType.FullTime => "Полная занятость",
        EmploymentType.PartTime => "Частичная занятость",
        EmploymentType.Remote => "Удалённая работа",
        EmploymentType.Internship => "Стажировка",
        EmploymentType.Project => "Проектная работа",
        _ => type.ToString()
    };

    public static string Of(ApplicationStatus status) => status switch
    {
        ApplicationStatus.Sent => "Отправлен",
        ApplicationStatus.Viewed => "Просмотрен",
        ApplicationStatus.Invited => "Приглашение",
        ApplicationStatus.Rejected => "Отказ",
        ApplicationStatus.Accepted => "Принят",
        ApplicationStatus.Cancelled => "Отменён",
        _ => status.ToString()
    };

    public static string Money(decimal value) => value.ToString("#,0", Ru);

    public static string Salary(decimal? from, decimal? to, Currency currency)
    {
        return (from, to) switch
        {
            ({ } f, { } t) => $"{Money(f)} – {Money(t)} {currency}",
            ({ } f, null) => $"от {Money(f)} {currency}",
            (null, { } t) => $"до {Money(t)} {currency}",
            _ => "Зарплата не указана"
        };
    }

    public static string Ago(DateTime date)
    {
        var days = (DateTime.Today - date.Date).Days;
        return days switch
        {
            <= 0 => "сегодня",
            1 => "вчера",
            < 30 => $"{days} {Plural(days, "день", "дня", "дней")} назад",
            _ => date.ToString("d MMMM yyyy", Ru)
        };
    }

    public static string Date(DateTime date) => date.ToString("d MMMM yyyy", Ru);

    // 1 вакансия, 2 вакансии, 5 вакансий
    public static string Plural(int count, string one, string few, string many)
    {
        var n = Math.Abs(count) % 100;
        if (n is >= 11 and <= 14)
            return many;
        return (n % 10) switch
        {
            1 => one,
            2 or 3 or 4 => few,
            _ => many
        };
    }

    public static string Initials(string name)
    {
        var words = name.Replace("«", " ").Replace("»", " ").Replace("\"", " ")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 0 && char.IsLetter(w[0]) && !IsLegalForm(w))
            .ToList();
        if (words.Count == 0)
            return "?";
        return words.Count == 1
            ? words[0][..Math.Min(2, words[0].Length)].ToUpper(Ru)
            : $"{char.ToUpper(words[0][0], Ru)}{char.ToUpper(words[1][0], Ru)}";
    }

    // Один и тот же цвет аватара для одной и той же компании
    public static string AvatarColor(string name)
    {
        string[] palette = { "#0A66C2", "#057642", "#915907", "#7A3E9D", "#B24020", "#0E7C86", "#4A5AC9", "#C2185B" };
        var hash = name.Aggregate(17, (acc, ch) => unchecked(acc * 31 + ch));
        return palette[Math.Abs(hash % palette.Length)];
    }

    private static bool IsLegalForm(string word) =>
        word is "ООО" or "ОАО" or "ЗАО" or "ЧУП" or "УП" or "ИП" or "ОДО" or "ЧП" or "РУП";
}
