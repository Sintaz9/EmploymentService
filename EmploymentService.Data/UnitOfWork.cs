using EmploymentService.Data.Repositories;
using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Interfaces;

namespace EmploymentService.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        JobSeekers = new Repository<JobSeekerProfile>(context);
        Employers = new Repository<EmployerProfile>(context);
        Categories = new Repository<Category>(context);
        Vacancies = new Repository<Vacancy>(context);
        Resumes = new Repository<Resume>(context);
        Applications = new Repository<JobApplication>(context);
        Reviews = new Repository<Review>(context);
        Complaints = new Repository<Complaint>(context);
        Notifications = new Repository<Notification>(context);
        CurrencyRates = new Repository<CurrencyRate>(context);
    }

    public IUserRepository Users { get; }
    public IRepository<JobSeekerProfile> JobSeekers { get; }
    public IRepository<EmployerProfile> Employers { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<Vacancy> Vacancies { get; }
    public IRepository<Resume> Resumes { get; }
    public IRepository<JobApplication> Applications { get; }
    public IRepository<Review> Reviews { get; }
    public IRepository<Complaint> Complaints { get; }
    public IRepository<Notification> Notifications { get; }
    public IRepository<CurrencyRate> CurrencyRates { get; }

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
