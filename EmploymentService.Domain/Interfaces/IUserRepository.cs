using EmploymentService.Domain.Entities;

namespace EmploymentService.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailWithProfileAsync(string email);
    Task<User?> GetByIdWithProfileAsync(int id);
}
