namespace EmploymentService.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
}
