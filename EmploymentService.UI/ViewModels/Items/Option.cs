namespace EmploymentService.UI.ViewModels.Items;

// Элемент выпадающего списка: значение + подпись (Value = null означает «Все»)
public record Option<T>(T Value, string Text)
{
    public override string ToString() => Text;
}
