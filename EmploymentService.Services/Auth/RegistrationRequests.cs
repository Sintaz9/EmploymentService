namespace EmploymentService.Services.Auth;

public record JobSeekerRegistration(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Phone,
    string? City);

public record EmployerRegistration(
    string Email,
    string Password,
    string CompanyName,
    string Unp,
    string? Phone,
    string? City);
