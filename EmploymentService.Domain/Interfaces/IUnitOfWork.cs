using EmploymentService.Domain.Entities;

namespace EmploymentService.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRepository<JobSeekerProfile> JobSeekers { get; }
    IRepository<EmployerProfile> Employers { get; }
    IRepository<Category> Categories { get; }
    IRepository<Vacancy> Vacancies { get; }
    IRepository<Resume> Resumes { get; }
    IRepository<JobApplication> Applications { get; }
    IRepository<Review> Reviews { get; }
    IRepository<Complaint> Complaints { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<CurrencyRate> CurrencyRates { get; }

    Task<int> SaveChangesAsync();
}
