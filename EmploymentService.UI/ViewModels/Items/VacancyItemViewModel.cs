using CommunityToolkit.Mvvm.ComponentModel;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Vacancies;
using EmploymentService.UI.Helpers;

namespace EmploymentService.UI.ViewModels.Items;

public partial class VacancyItemViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasApplied), nameof(ApplicationStatusText), nameof(CanApply))]
    private ApplicationStatus? _applicationStatus;

    public VacancyItemViewModel(VacancyListItem item)
    {
        var vacancy = item.Vacancy;
        Id = vacancy.Id;
        Title = vacancy.Title;
        CompanyName = vacancy.Employer.CompanyName;
        CompanyDescription = vacancy.Employer.Description;
        CompanyInitials = DisplayText.Initials(CompanyName);
        AvatarColor = DisplayText.AvatarColor(CompanyName);
        City = vacancy.City;
        CategoryName = vacancy.Category.Name;
        EmploymentTypeText = DisplayText.Of(vacancy.EmploymentType);
        SalaryText = DisplayText.Salary(vacancy.SalaryFrom, vacancy.SalaryTo, vacancy.Currency);
        HasSalary = vacancy.SalaryFrom != null || vacancy.SalaryTo != null;
        if (vacancy.Currency != Currency.BYN && HasSalary)
            SalaryInBynText = "≈ " + DisplayText.Salary(item.SalaryFromByn, item.SalaryToByn, Currency.BYN);
        PostedText = DisplayText.Ago(vacancy.CreatedAt);
        Description = vacancy.Description;
        Requirements = vacancy.Requirements;
    }

    public int Id { get; }
    public string Title { get; }
    public string CompanyName { get; }
    public string? CompanyDescription { get; }
    public string CompanyInitials { get; }
    public string AvatarColor { get; }
    public string City { get; }
    public string CategoryName { get; }
    public string EmploymentTypeText { get; }
    public string SalaryText { get; }
    public bool HasSalary { get; }
    public string? SalaryInBynText { get; }
    public string PostedText { get; }
    public string Description { get; }
    public string? Requirements { get; }

    // Отменённый отклик не мешает откликнуться снова
    public bool HasApplied => ApplicationStatus is { } s && s != Domain.Enums.ApplicationStatus.Cancelled;
    public bool CanApply => !HasApplied;
    public string? ApplicationStatusText => HasApplied ? "Отклик: " + DisplayText.Of(ApplicationStatus!.Value).ToLower() : null;
}
