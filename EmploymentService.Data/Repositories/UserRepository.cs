using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmploymentService.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public Task<User?> GetByEmailWithProfileAsync(string email) =>
        WithProfiles().FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdWithProfileAsync(int id) =>
        WithProfiles().FirstOrDefaultAsync(u => u.Id == id);

    private IQueryable<User> WithProfiles() =>
        Set.Include(u => u.JobSeekerProfile).Include(u => u.EmployerProfile);
}
