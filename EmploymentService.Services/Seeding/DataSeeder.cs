using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Services.Security;

namespace EmploymentService.Services.Seeding;

public class DataSeeder : IDataSeeder
{
    public const string AdminEmail = "admin@employment.by";
    public const string DemoPassword = "admin123";

    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly IPasswordHasher _hasher;

    public DataSeeder(IUnitOfWorkFactory uowFactory, IPasswordHasher hasher)
    {
        _uowFactory = uowFactory;
        _hasher = hasher;
    }

    public async Task SeedAsync()
    {
        using var uow = _uowFactory.Create();
        if (await uow.Users.AnyAsync(u => u.Role == UserRole.Admin))
            return;

        await uow.Users.AddAsync(CreateUser(AdminEmail, UserRole.Admin));

        var employer = CreateUser("hr@techsoft.by", UserRole.Employer);
        employer.EmployerProfile = new EmployerProfile
        {
            CompanyName = "ООО «ТехСофт»",
            Unp = "190000001",
            City = "Минск",
            Description = "Разработка программного обеспечения на заказ.",
            VerificationStatus = VerificationStatus.Approved
        };
        await uow.Users.AddAsync(employer);

        var seeker = CreateUser("ivanov@mail.by", UserRole.JobSeeker);
        seeker.JobSeekerProfile = new JobSeekerProfile
        {
            FirstName = "Иван",
            LastName = "Иванов",
            City = "Минск"
        };
        await uow.Users.AddAsync(seeker);

        await uow.SaveChangesAsync();
    }

    private User CreateUser(string email, UserRole role)
    {
        var (hash, salt) = _hasher.Hash(DemoPassword);
        return new User { Email = email, PasswordHash = hash, PasswordSalt = salt, Role = role };
    }
}
