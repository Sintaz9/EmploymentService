using EmploymentService.Domain.Entities;
using EmploymentService.UI.Helpers;

namespace EmploymentService.UI.ViewModels.Items;

public class ResumeItemViewModel
{
    public ResumeItemViewModel(Resume resume)
    {
        Resume = resume;
        Id = resume.Id;
        Title = resume.Title;
        SalaryText = resume.DesiredSalary is { } salary
            ? $"{DisplayText.Money(salary)} {resume.Currency}"
            : "Зарплата по договорённости";
        UpdatedText = "Обновлено " + DisplayText.Ago(resume.UpdatedAt);
        Skills = string.IsNullOrWhiteSpace(resume.Skills)
            ? Array.Empty<string>()
            : resume.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    public Resume Resume { get; }
    public int Id { get; }
    public string Title { get; }
    public string SalaryText { get; }
    public string UpdatedText { get; }
    public IReadOnlyList<string> Skills { get; }
}
