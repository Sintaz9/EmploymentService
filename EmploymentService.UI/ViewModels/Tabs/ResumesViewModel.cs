using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Resumes;
using EmploymentService.Services.Session;
using EmploymentService.UI.Dialogs;
using EmploymentService.UI.Messages;
using EmploymentService.UI.ViewModels.Items;

namespace EmploymentService.UI.ViewModels.Tabs;

public partial class ResumesViewModel : TabViewModelBase
{
    private readonly ISessionService _session;
    private readonly IResumeService _resumeService;
    private readonly IDialogService _dialogs;

    [ObservableProperty]
    private ResumeItemViewModel? _selectedResume;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditorTitle))]
    private bool _isEditorOpen;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditorTitle))]
    private bool _isNew;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _desiredSalary = string.Empty;

    [ObservableProperty]
    private Currency _currency = Currency.BYN;

    [ObservableProperty]
    private string _skills = string.Empty;

    [ObservableProperty]
    private string _about = string.Empty;

    [ObservableProperty]
    private string _experience = string.Empty;

    [ObservableProperty]
    private string _education = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    public ResumesViewModel(ISessionService session, IResumeService resumeService, IDialogService dialogs)
        : base("Резюме", "\uE8A5")
    {
        _session = session;
        _resumeService = resumeService;
        _dialogs = dialogs;
    }

    public ObservableCollection<ResumeItemViewModel> Resumes { get; } = new();
    public IReadOnlyList<Currency> Currencies { get; } = Enum.GetValues<Currency>();
    public string EditorTitle => IsNew ? "Новое резюме" : "Редактирование резюме";

    private int JobSeekerId => _session.CurrentUser!.Id;

    public override async Task LoadAsync() => await ReloadAsync(SelectedResume?.Id);

    private async Task ReloadAsync(int? selectId)
    {
        var resumes = await _resumeService.GetByJobSeekerAsync(JobSeekerId);
        Resumes.Clear();
        foreach (var resume in resumes)
            Resumes.Add(new ResumeItemViewModel(resume));

        SelectedResume = Resumes.FirstOrDefault(r => r.Id == selectId) ?? Resumes.FirstOrDefault();
        if (SelectedResume == null)
            IsEditorOpen = false;
    }

    partial void OnSelectedResumeChanged(ResumeItemViewModel? value)
    {
        if (value == null)
            return;

        var resume = value.Resume;
        IsNew = false;
        Title = resume.Title;
        DesiredSalary = resume.DesiredSalary?.ToString("0.##", CultureInfo.CurrentCulture) ?? string.Empty;
        Currency = resume.Currency;
        Skills = resume.Skills ?? string.Empty;
        About = resume.About ?? string.Empty;
        Experience = resume.Experience ?? string.Empty;
        Education = resume.Education ?? string.Empty;
        ErrorMessage = null;
        IsEditorOpen = true;
    }

    [RelayCommand]
    private void CreateNew()
    {
        SelectedResume = null;
        IsNew = true;
        Title = DesiredSalary = Skills = About = Experience = Education = string.Empty;
        Currency = Currency.BYN;
        ErrorMessage = null;
        IsEditorOpen = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = null;
        decimal? salary = null;
        if (!string.IsNullOrWhiteSpace(DesiredSalary))
        {
            if (!decimal.TryParse(DesiredSalary.Replace(" ", ""), NumberStyles.Number, CultureInfo.CurrentCulture,
                    out var parsed))
            {
                ErrorMessage = "Желаемая зарплата должна быть числом.";
                return;
            }
            salary = parsed;
        }

        var input = new ResumeInput(IsNew ? null : SelectedResume?.Id, Title, About, Experience, Education, Skills,
            salary, Currency);
        var result = await _resumeService.SaveAsync(JobSeekerId, input);
        if (!result.Success)
        {
            ErrorMessage = result.Error;
            return;
        }

        WeakReferenceMessenger.Default.Send(new ToastMessage(IsNew ? "Резюме создано" : "Изменения сохранены"));
        await ReloadAsync(result.Value!.Id);
    }

    [RelayCommand]
    private async Task CancelEditAsync()
    {
        ErrorMessage = null;
        if (IsNew)
        {
            IsEditorOpen = false;
            await ReloadAsync(null);
        }
        else
        {
            OnSelectedResumeChanged(SelectedResume);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedResume is not { } resume)
            return;

        var confirmed = await _dialogs.ConfirmAsync("Удалить резюме?",
            $"Резюме «{resume.Title}» будет удалено без возможности восстановления.", "Удалить", isDanger: true);
        if (!confirmed)
            return;

        var result = await _resumeService.DeleteAsync(JobSeekerId, resume.Id);
        if (!result.Success)
        {
            WeakReferenceMessenger.Default.Send(new ToastMessage(result.Error!, IsError: true));
            return;
        }

        WeakReferenceMessenger.Default.Send(new ToastMessage("Резюме удалено"));
        await ReloadAsync(null);
    }
}
