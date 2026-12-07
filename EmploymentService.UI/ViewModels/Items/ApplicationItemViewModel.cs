using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Applications.States;
using EmploymentService.UI.Helpers;

namespace EmploymentService.UI.ViewModels.Items;

public class ApplicationItemViewModel
{
    public ApplicationItemViewModel(JobApplication application)
    {
        var state = ApplicationState.For(application.Status);
        Id = application.Id;
        VacancyTitle = application.Vacancy.Title;
        CompanyName = application.Vacancy.Employer.CompanyName;
        CompanyInitials = DisplayText.Initials(CompanyName);
        AvatarColor = DisplayText.AvatarColor(CompanyName);
        City = application.Vacancy.City;
        SalaryText = DisplayText.Salary(application.Vacancy.SalaryFrom, application.Vacancy.SalaryTo,
            application.Vacancy.Currency);
        ResumeTitle = application.Resume.Title;
        CoverLetter = application.CoverLetter;
        Status = application.Status;
        StatusText = DisplayText.Of(application.Status);
        IsActive = state.IsActive;
        CanCancel = state.CanCancel;
        CreatedText = "Отклик от " + DisplayText.Date(application.CreatedAt);
        UpdatedText = application.UpdatedAt > application.CreatedAt.AddMinutes(1)
            ? "обновлён " + DisplayText.Ago(application.UpdatedAt)
            : null;
    }

    public int Id { get; }
    public string VacancyTitle { get; }
    public string CompanyName { get; }
    public string CompanyInitials { get; }
    public string AvatarColor { get; }
    public string City { get; }
    public string SalaryText { get; }
    public string ResumeTitle { get; }
    public string? CoverLetter { get; }
    public ApplicationStatus Status { get; }
    public string StatusText { get; }
    public bool IsActive { get; }
    public bool CanCancel { get; }
    public string CreatedText { get; }
    public string? UpdatedText { get; }
}
