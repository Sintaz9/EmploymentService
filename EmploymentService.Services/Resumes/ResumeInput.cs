namespace EmploymentService.Services.Resumes;

public record ResumeInput(
    int? Id,
    string Title,
    string? About,
    string? Experience,
    string? Education,
    string? Skills,
    decimal? DesiredSalary,
    Domain.Enums.Currency Currency);
