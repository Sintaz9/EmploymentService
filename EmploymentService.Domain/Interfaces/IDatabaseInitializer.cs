namespace EmploymentService.Domain.Interfaces;

public interface IDatabaseInitializer
{
    Task MigrateAsync();
}
