namespace EmploymentService.Domain.Interfaces;

public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}
