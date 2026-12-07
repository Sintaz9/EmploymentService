using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Services.Common;

namespace EmploymentService.Services.Resumes;

public class ResumeService : IResumeService
{
    public const int MaxResumesPerJobSeeker = 5;

    private readonly IUnitOfWorkFactory _uowFactory;

    public ResumeService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<IReadOnlyList<Resume>> GetByJobSeekerAsync(int jobSeekerId)
    {
        using var uow = _uowFactory.Create();
        var resumes = await uow.Resumes.FindAsync(r => r.JobSeekerId == jobSeekerId);
        return resumes.OrderByDescending(r => r.UpdatedAt).ToList();
    }

    public async Task<OperationResult<Resume>> SaveAsync(int jobSeekerId, ResumeInput input)
    {
        var error = Validate(input);
        if (error != null)
            return OperationResult<Resume>.Fail(error);

        using var uow = _uowFactory.Create();
        Resume resume;
        if (input.Id is { } id)
        {
            var existing = await uow.Resumes.GetByIdAsync(id);
            // Соискатель может изменять только свои резюме
            if (existing == null || existing.JobSeekerId != jobSeekerId)
                return OperationResult<Resume>.Fail("Резюме не найдено.");
            resume = existing;
        }
        else
        {
            if (await uow.Resumes.CountAsync(r => r.JobSeekerId == jobSeekerId) >= MaxResumesPerJobSeeker)
                return OperationResult<Resume>.Fail($"Можно создать не более {MaxResumesPerJobSeeker} резюме.");
            resume = new Resume { JobSeekerId = jobSeekerId };
            await uow.Resumes.AddAsync(resume);
        }

        resume.Title = input.Title.Trim();
        resume.About = Validation.TrimToNull(input.About);
        resume.Experience = Validation.TrimToNull(input.Experience);
        resume.Education = Validation.TrimToNull(input.Education);
        resume.Skills = NormalizeSkills(input.Skills);
        resume.DesiredSalary = input.DesiredSalary;
        resume.Currency = input.Currency;
        resume.UpdatedAt = DateTime.Now;

        await uow.SaveChangesAsync();
        return OperationResult<Resume>.Ok(resume);
    }

    public async Task<OperationResult> DeleteAsync(int jobSeekerId, int resumeId)
    {
        using var uow = _uowFactory.Create();
        var resume = await uow.Resumes.GetByIdAsync(resumeId);
        if (resume == null || resume.JobSeekerId != jobSeekerId)
            return OperationResult.Fail("Резюме не найдено.");

        if (await uow.Applications.AnyAsync(a => a.ResumeId == resumeId))
            return OperationResult.Fail("По этому резюме уже есть отклики, поэтому его нельзя удалить.");

        uow.Resumes.Remove(resume);
        await uow.SaveChangesAsync();
        return OperationResult.Ok();
    }

    private static string? Validate(ResumeInput input)
    {
        var error = Validation.Required(input.Title, "Должность")
                    ?? Validation.MaxLength(input.Title, 200, "Должность")
                    ?? Validation.MaxLength(input.Skills, 1000, "Навыки")
                    ?? Validation.MaxLength(input.About, 4000, "О себе")
                    ?? Validation.MaxLength(input.Experience, 4000, "Опыт работы")
                    ?? Validation.MaxLength(input.Education, 4000, "Образование");
        if (error != null)
            return error;

        if (input.DesiredSalary is { } salary && (salary <= 0 || salary > 1_000_000))
            return "Желаемая зарплата должна быть от 1 до 1 000 000.";

        return null;
    }

    // «c#,  WPF ,sql» -> «c#, WPF, sql»
    private static string? NormalizeSkills(string? skills)
    {
        if (string.IsNullOrWhiteSpace(skills))
            return null;
        var parts = skills.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase);
        return string.Join(", ", parts);
    }
}
