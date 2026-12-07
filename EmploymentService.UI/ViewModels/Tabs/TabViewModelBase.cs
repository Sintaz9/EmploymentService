using CommunityToolkit.Mvvm.ComponentModel;

namespace EmploymentService.UI.ViewModels.Tabs;

public abstract class TabViewModelBase : ObservableObject
{
    protected TabViewModelBase(string title, string glyph)
    {
        Title = title;
        Glyph = glyph;
    }

    public string Title { get; }

    // Символ из шрифта Segoe MDL2 Assets
    public string Glyph { get; }

    public virtual Task LoadAsync() => Task.CompletedTask;
}
