using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EmploymentService.Domain.Enums;
using EmploymentService.Services.Applications;
using EmploymentService.Services.Resumes;
using EmploymentService.Services.Session;
using EmploymentService.Services.Vacancies;
using EmploymentService.UI.Helpers;
using EmploymentService.UI.Messages;
using EmploymentService.UI.ViewModels.Items;

namespace EmploymentService.UI.ViewModels.Tabs;

public partial class VacanciesViewModel : TabViewModelBase
{
    private readonly ISessionService _session;
    private readonly IVacancyService _vacancyService;
    private readonly IResumeService _resumeService;
    private readonly IApplicationService _applicationService;
    private bool _filtersLoaded;
    private bool _suppressAutoSearch;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private Option<int?>? _selectedCategory;

    [ObservableProperty]
    private string? _selectedCity;

    [ObservableProperty]
    private Option<EmploymentType?>? _selectedEmploymentType;

    [ObservableProperty]
    private string _minSalaryText = string.Empty;

    [ObservableProperty]
    private Option<VacancySort>? _selectedSort;

    [ObservableProperty]
    private VacancyItemViewModel? _selectedVacancy;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _resultsText;

    [ObservableProperty]
    private string? _filterError;

    [ObservableProperty]
    private bool _isApplyPanelOpen;

    [ObservableProperty]
    private ResumeItemViewModel? _selectedResume;

    [ObservableProperty]
    private string _coverLetter = string.Empty;

    [ObservableProperty]
    private string? _applyError;

    public VacanciesViewModel(ISessionService session, IVacancyService vacancyService, IResumeService resumeService,
        IApplicationService applicationService)
        : base("Вакансии", "\uE821")
    {
        _session = session;
        _vacancyService = vacancyService;
        _resumeService = resumeService;
        _applicationService = applicationService;

        EmploymentTypes.Add(new Option<EmploymentType?>(null, "Любой график"));
        foreach (var type in Enum.GetValues<EmploymentType>())
            EmploymentTypes.Add(new Option<EmploymentType?>(type, DisplayText.Of(type)));

        Sorts.Add(new Option<VacancySort>(VacancySort.Newest, "Сначала новые"));
        Sorts.Add(new Option<VacancySort>(VacancySort.SalaryDesc, "По убыванию зарплаты"));

        _suppressAutoSearch = true;
        SelectedEmploymentType = EmploymentTypes[0];
        SelectedSort = Sorts[0];
        _suppressAutoSearch = false;
    }

    public ObservableCollection<Option<int?>> Categories { get; } = new();
    public ObservableCollection<string> Cities { get; } = new();
    public ObservableCollection<Option<EmploymentType?>> EmploymentTypes { get; } = new();
    public ObservableCollection<Option<VacancySort>> Sorts { get; } = new();
    public ObservableCollection<VacancyItemViewModel> Vacancies { get; } = new();
    public ObservableCollection<ResumeItemViewModel> MyResumes { get; } = new();

    private const string AllCities = "Все города";
    private int JobSeekerId => _session.CurrentUser!.Id;

    public override async Task LoadAsync()
    {
        if (!_filtersLoaded)
        {
            await LoadFiltersAsync();
            _filtersLoaded = true;
        }
        RestoreEmptyFilters();
        await SearchAsync();
    }

    private async Task LoadFiltersAsync()
    {
        _suppressAutoSearch = true;
        Categories.Clear();
        Categories.Add(new Option<int?>(null, "Все категории"));
        foreach (var category in await _vacancyService.GetCategoriesAsync())
            Categories.Add(new Option<int?>(category.Id, category.Name));
        SelectedCategory = Categories[0];

        Cities.Clear();
        Cities.Add(AllCities);
        foreach (var city in await _vacancyService.GetCitiesAsync())
            Cities.Add(city);
        SelectedCity = AllCities;
        _suppressAutoSearch = false;
    }

    // При пересоздании представления ComboBox может сбросить выбор в null — возвращаем значения «Все»
    private void RestoreEmptyFilters()
    {
        _suppressAutoSearch = true;
        SelectedCategory ??= Categories.FirstOrDefault();
        SelectedCity ??= AllCities;
        SelectedEmploymentType ??= EmploymentTypes[0];
        SelectedSort ??= Sorts[0];
        _suppressAutoSearch = false;
    }

    // Выпадающие списки применяются сразу, текстовые поля — по Enter или кнопке «Найти»
    partial void OnSelectedCategoryChanged(Option<int?>? value) => AutoSearch(value);
    partial void OnSelectedCityChanged(string? value) => AutoSearch(value);
    partial void OnSelectedEmploymentTypeChanged(Option<EmploymentType?>? value) => AutoSearch(value);
    partial void OnSelectedSortChanged(Option<VacancySort>? value) => AutoSearch(value);

    partial void OnSelectedVacancyChanged(VacancyItemViewModel? value) => CloseApplyPanel();

    private void AutoSearch(object? newValue)
    {
        if (newValue != null && !_suppressAutoSearch && _filtersLoaded)
            SearchCommand.Execute(null);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        FilterError = null;
        decimal? minSalary = null;
        if (!string.IsNullOrWhiteSpace(MinSalaryText))
        {
            if (!decimal.TryParse(MinSalaryText.Replace(" ", ""), NumberStyles.Number, CultureInfo.CurrentCulture,
                    out var parsed) || parsed < 0)
            {
                FilterError = "Зарплата должна быть положительным числом.";
                return;
            }
            minSalary = parsed;
        }

        IsLoading = true;
        try
        {
            var filter = new VacancyFilter(
                SearchText,
                SelectedCategory?.Value,
                SelectedCity == AllCities ? null : SelectedCity,
                SelectedEmploymentType?.Value,
                minSalary,
                SelectedSort?.Value ?? VacancySort.Newest);

            var items = await _vacancyService.SearchAsync(filter);
            var statuses = await _applicationService.GetStatusesByVacancyAsync(JobSeekerId);
            var selectedId = SelectedVacancy?.Id;

            Vacancies.Clear();
            foreach (var item in items)
            {
                var vm = new VacancyItemViewModel(item);
                if (statuses.TryGetValue(vm.Id, out var status))
                    vm.ApplicationStatus = status;
                Vacancies.Add(vm);
            }

            SelectedVacancy = Vacancies.FirstOrDefault(v => v.Id == selectedId) ?? Vacancies.FirstOrDefault();
            ResultsText = Vacancies.Count == 0
                ? "Ничего не найдено"
                : $"Найдено {Vacancies.Count} {DisplayText.Plural(Vacancies.Count, "вакансия", "вакансии", "вакансий")}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ResetFiltersAsync()
    {
        _suppressAutoSearch = true;
        SearchText = string.Empty;
        MinSalaryText = string.Empty;
        SelectedCategory = Categories.FirstOrDefault();
        SelectedCity = AllCities;
        SelectedEmploymentType = EmploymentTypes[0];
        SelectedSort = Sorts[0];
        _suppressAutoSearch = false;
        await SearchAsync();
    }

    [RelayCommand]
    private async Task OpenApplyPanelAsync()
    {
        ApplyError = null;
        CoverLetter = string.Empty;
        MyResumes.Clear();
        foreach (var resume in await _resumeService.GetByJobSeekerAsync(JobSeekerId))
            MyResumes.Add(new ResumeItemViewModel(resume));
        SelectedResume = MyResumes.FirstOrDefault();
        IsApplyPanelOpen = true;
    }

    [RelayCommand]
    private void CloseApplyPanel()
    {
        IsApplyPanelOpen = false;
        ApplyError = null;
    }

    [RelayCommand]
    private async Task SubmitApplicationAsync()
    {
        if (SelectedVacancy is not { } vacancy)
            return;
        if (SelectedResume is not { } resume)
        {
            ApplyError = "Выберите резюме.";
            return;
        }

        var result = await _applicationService.ApplyAsync(JobSeekerId, vacancy.Id, resume.Id, CoverLetter);
        if (!result.Success)
        {
            ApplyError = result.Error;
            return;
        }

        vacancy.ApplicationStatus = ApplicationStatus.Sent;
        IsApplyPanelOpen = false;
        WeakReferenceMessenger.Default.Send(new ToastMessage($"Отклик на «{vacancy.Title}» отправлен"));
    }

    [RelayCommand]
    private void GoToResumes() => WeakReferenceMessenger.Default.Send(new SwitchTabMessage(typeof(ResumesViewModel)));
}
