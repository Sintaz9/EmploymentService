using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace EmploymentService.UI.Converters;

// Показывает «пустое состояние», когда в списке нет элементов (Invert — наоборот)
public class ZeroToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        (value is 0) ^ Invert ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
