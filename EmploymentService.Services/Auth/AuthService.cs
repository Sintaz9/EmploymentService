using System.Text.RegularExpressions;
using EmploymentService.Domain.Entities;
using EmploymentService.Domain.Enums;
using EmploymentService.Domain.Interfaces;
using EmploymentService.Services.Security;
using EmploymentService.Services.Session;

namespace EmploymentService.Services.Auth;

public class AuthService : IAuthService
{
    private const int MinPasswordLength = 6;
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex UnpRegex = new(@"^\d{9}$", RegexOptions.Compiled);

    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly IPasswordHasher _hasher;
    private readonly ISessionService _session;

    public AuthService(IUnitOfWorkFactory uowFactory, IPasswordHasher hasher, ISessionService session)
    {
        _uowFactory = uowFactory;
        _hasher = hasher;
        _session = session;
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        email = Normalize(email);
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            return AuthResult.Fail("Введите email и пароль.");

        using var uow = _uowFactory.Create();
        var user = await uow.Users.GetByEmailWithProfileAsync(email);

        if (user == null || !_hasher.Verify(password, user.PasswordHash, user.PasswordSalt))
            return AuthResult.Fail("Неверный email или пароль.");

        if (user.IsBlocked)
            return AuthResult.Fail("Учётная запись заблокирована администратором.");

        _session.Start(user);
        return AuthResult.Ok(user);
    }

    public async Task<AuthResult> RegisterJobSeekerAsync(JobSeekerRegistration request)
    {
        var error = ValidateCredentials(request.Email, request.Password);
        if (error == null && (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName)))
            error = "Укажите имя и фамилию.";
        error ??= CheckLength(request.FirstName, 100, "Имя")
                  ?? CheckLength(request.LastName, 100, "Фамилия")
                  ?? CheckLength(request.Phone, 30, "Телефон")
                  ?? CheckLength(request.City, 100, "Город");
        if (error != null)
            return AuthResult.Fail(error);

        using var uow = _uowFactory.Create();
        var email = Normalize(request.Email);
        if (await uow.Users.AnyAsync(u => u.Email == email))
            return AuthResult.Fail("Пользователь с таким email уже зарегистрирован.");

        var user = CreateUser(email, request.Password, UserRole.JobSeeker);
        user.JobSeekerProfile = new JobSeekerProfile
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Phone = request.Phone?.Trim(),
            City = request.City?.Trim()
        };

        await uow.Users.AddAsync(user);
        await uow.SaveChangesAsync();

        _session.Start(user);
        return AuthResult.Ok(user);
    }

    public async Task<AuthResult> RegisterEmployerAsync(EmployerRegistration request)
    {
        var error = ValidateCredentials(request.Email, request.Password);
        if (error == null && string.IsNullOrWhiteSpace(request.CompanyName))
            error = "Укажите название организации.";
        if (error == null && !UnpRegex.IsMatch(request.Unp.Trim()))
            error = "УНП должен состоять из 9 цифр.";
        error ??= CheckLength(request.CompanyName, 200, "Название организации")
                  ?? CheckLength(request.Phone, 30, "Телефон")
                  ?? CheckLength(request.City, 100, "Город");
        if (error != null)
            return AuthResult.Fail(error);

        using var uow = _uowFactory.Create();
        var email = Normalize(request.Email);
        var unp = request.Unp.Trim();
        if (await uow.Users.AnyAsync(u => u.Email == email))
            return AuthResult.Fail("Пользователь с таким email уже зарегистрирован.");
        if (await uow.Employers.AnyAsync(e => e.Unp == unp))
            return AuthResult.Fail("Организация с таким УНП уже зарегистрирована.");

        var user = CreateUser(email, request.Password, UserRole.Employer);
        user.EmployerProfile = new EmployerProfile
        {
            CompanyName = request.CompanyName.Trim(),
            Unp = unp,
            Phone = request.Phone?.Trim(),
            City = request.City?.Trim(),
            VerificationStatus = VerificationStatus.Pending
        };

        await uow.Users.AddAsync(user);
        await uow.SaveChangesAsync();

        _session.Start(user);
        return AuthResult.Ok(user);
    }

    public void Logout() => _session.End();

    private User CreateUser(string email, string password, UserRole role)
    {
        var (hash, salt) = _hasher.Hash(password);
        return new User { Email = email, PasswordHash = hash, PasswordSalt = salt, Role = role };
    }

    private static string? ValidateCredentials(string email, string password)
    {
        var normalized = Normalize(email);
        if (!EmailRegex.IsMatch(normalized) || normalized.Length > 256)
            return "Введите корректный email.";
        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
            return $"Пароль должен содержать не менее {MinPasswordLength} символов.";
        return null;
    }

    private static string? CheckLength(string? value, int maxLength, string fieldName) =>
        value != null && value.Trim().Length > maxLength
            ? $"Поле «{fieldName}» не должно превышать {maxLength} символов."
            : null;

    private static string Normalize(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();
}
