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
        await SeedUsersAsync();
        await SeedDemoContentAsync();
    }

    private async Task SeedUsersAsync()
    {
        using var uow = _uowFactory.Create();
        if (await uow.Users.AnyAsync(u => u.Role == UserRole.Admin))
            return;

        await uow.Users.AddAsync(CreateUser(AdminEmail, UserRole.Admin));
        await uow.Users.AddAsync(CreateEmployer("hr@techsoft.by", "ООО «ТехСофт»", "190000001", "Минск",
            "Разработка программного обеспечения на заказ."));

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

    // Демо-вакансии и резюме добавляются один раз, чтобы каталог не был пустым
    private async Task SeedDemoContentAsync()
    {
        using var uow = _uowFactory.Create();
        if (await uow.Vacancies.AnyAsync(_ => true))
            return;

        var techSoft = await uow.Users.GetByEmailWithProfileAsync("hr@techsoft.by");
        if (techSoft?.EmployerProfile == null)
            return;

        var logistics = await GetOrCreateEmployerAsync(uow, "hr@bellogistic.by", "ОАО «БелЛогистик»", "190000002",
            "Гомель", "Международные грузоперевозки и складская логистика.");
        var clinic = await GetOrCreateEmployerAsync(uow, "job@medcenter.by", "ЧУП «МедЦентр Здоровье»", "190000003",
            "Брест", "Сеть медицинских центров в Брестской области.");
        var retail = await GetOrCreateEmployerAsync(uow, "career@eurotorg.by", "ООО «ЕвроТорг Плюс»", "190000004",
            "Минск", "Розничная торговля продуктами питания.");

        var now = DateTime.Now;
        var vacancies = new List<Vacancy>
        {
            Vacancy(techSoft.EmployerProfile, 1, "Junior C# разработчик", "Минск", EmploymentType.FullTime, 1500, 2500, Currency.BYN, now.AddHours(-3),
                "Разработка настольных приложений на WPF и веб-сервисов на ASP.NET Core в команде из 6 человек. Наставник на испытательный срок.",
                "C#, ООП, основы SQL, Git. Будет плюсом: WPF, MVVM, Entity Framework."),
            Vacancy(techSoft.EmployerProfile, 1, "Middle .NET разработчик", "Минск", EmploymentType.Remote, 1800, 2600, Currency.USD, now.AddDays(-1),
                "Развитие B2B-платформы для логистических компаний. Полностью удалённая работа, гибкий график.",
                "Опыт от 2 лет, ASP.NET Core, EF Core, MS SQL Server, понимание принципов SOLID."),
            Vacancy(techSoft.EmployerProfile, 1, "QA-инженер (ручное тестирование)", "Минск", EmploymentType.FullTime, 1200, 1800, Currency.BYN, now.AddDays(-2),
                "Тестирование десктопных и веб-приложений, написание тест-кейсов и баг-репортов.",
                "Знание теории тестирования, внимательность, английский от A2."),
            Vacancy(techSoft.EmployerProfile, 1, "Стажёр-программист", "Гродно", EmploymentType.Internship, 800, null, Currency.BYN, now.AddDays(-4),
                "Оплачиваемая стажировка на 3 месяца с возможностью трудоустройства.",
                "Студенты старших курсов IT-специальностей, базовое знание C# или Java."),
            Vacancy(techSoft.EmployerProfile, 9, "SMM-специалист", "Минск", EmploymentType.PartTime, 900, 1300, Currency.BYN, now.AddDays(-6),
                "Ведение социальных сетей компании, подготовка контент-плана и публикаций.",
                "Опыт ведения корпоративных аккаунтов, грамотная письменная речь."),
            Vacancy(logistics, 5, "Водитель-экспедитор категории CE", "Гомель", EmploymentType.FullTime, 2500, 3500, Currency.BYN, now.AddHours(-8),
                "Международные перевозки по странам ЕС и СНГ на современных тягачах.",
                "Категория CE, опыт международных рейсов от 1 года, карта водителя."),
            Vacancy(logistics, 5, "Логист", "Гомель", EmploymentType.FullTime, 1400, 2000, Currency.BYN, now.AddDays(-3),
                "Планирование маршрутов, поиск перевозчиков, сопровождение грузов.",
                "Опыт работы в логистике, знание Excel, стрессоустойчивость."),
            Vacancy(logistics, 3, "Бухгалтер", "Гомель", EmploymentType.FullTime, 1300, 1700, Currency.BYN, now.AddDays(-7),
                "Ведение участка расчётов с поставщиками и покупателями.",
                "Высшее экономическое образование, 1С:Бухгалтерия, опыт от 2 лет."),
            Vacancy(clinic, 7, "Врач-терапевт", "Брест", EmploymentType.FullTime, 2200, 3000, Currency.BYN, now.AddDays(-1),
                "Приём пациентов в современном медицинском центре, удобный график.",
                "Высшее медицинское образование, действующий сертификат."),
            Vacancy(clinic, 7, "Медицинская сестра", "Брест", EmploymentType.PartTime, 1000, 1400, Currency.BYN, now.AddDays(-5),
                "Работа в процедурном кабинете, сменный график 2/2.",
                "Среднее медицинское образование, опыт от 1 года."),
            Vacancy(retail, 2, "Продавец-кассир", "Минск", EmploymentType.FullTime, 1100, 1400, Currency.BYN, now.AddHours(-20),
                "Обслуживание покупателей, работа на кассе, выкладка товара.",
                "Ответственность, доброжелательность. Обучение за счёт компании."),
            Vacancy(retail, 2, "Менеджер по продажам B2B", "Витебск", EmploymentType.FullTime, 50000, 80000, Currency.RUB, now.AddDays(-2),
                "Работа с корпоративными клиентами из России, ведение переговоров и сделок.",
                "Опыт продаж от 1 года, знание CRM, готовность к командировкам."),
            Vacancy(retail, 6, "Бизнес-тренер", "Могилёв", EmploymentType.Project, 1200, null, Currency.EUR, now.AddDays(-9),
                "Проведение тренингов по клиентскому сервису для сотрудников магазинов.",
                "Опыт проведения тренингов, отличные коммуникативные навыки."),
            Vacancy(retail, 4, "Оператор производственной линии", "Могилёв", EmploymentType.FullTime, null, null, Currency.BYN, now.AddDays(-10),
                "Работа на линии фасовки продуктов питания, сменный график.",
                "Опыт не обязателен, обучение на месте.")
        };
        foreach (var vacancy in vacancies)
            await uow.Vacancies.AddAsync(vacancy);

        var seeker = await uow.Users.GetByEmailWithProfileAsync("ivanov@mail.by");
        if (seeker?.JobSeekerProfile != null && !await uow.Resumes.AnyAsync(r => r.JobSeekerId == seeker.Id))
        {
            await uow.Resumes.AddAsync(new Resume
            {
                JobSeekerId = seeker.Id,
                Title = "Junior C# разработчик",
                About = "Студент 3 курса ФИТ БГТУ. Интересуюсь разработкой настольных и веб-приложений.",
                Experience = "Учебные проекты: WPF-приложение «Служба занятости», консольные утилиты на C#.",
                Education = "БГТУ, факультет информационных технологий, 2023–2027.",
                Skills = "C#, WPF, MVVM, SQL, Git",
                DesiredSalary = 1500,
                Currency = Currency.BYN
            });
        }

        await uow.SaveChangesAsync();
    }

    private async Task<EmployerProfile> GetOrCreateEmployerAsync(IUnitOfWork uow, string email, string company,
        string unp, string city, string description)
    {
        var existing = await uow.Users.GetByEmailWithProfileAsync(email);
        if (existing?.EmployerProfile != null)
            return existing.EmployerProfile;

        var user = CreateEmployer(email, company, unp, city, description);
        await uow.Users.AddAsync(user);
        return user.EmployerProfile!;
    }

    private User CreateEmployer(string email, string company, string unp, string city, string description)
    {
        var user = CreateUser(email, UserRole.Employer);
        user.EmployerProfile = new EmployerProfile
        {
            CompanyName = company,
            Unp = unp,
            City = city,
            Description = description,
            VerificationStatus = VerificationStatus.Approved
        };
        return user;
    }

    private static Vacancy Vacancy(EmployerProfile employer, int categoryId, string title, string city, EmploymentType type,
        decimal? salaryFrom, decimal? salaryTo, Currency currency, DateTime createdAt, string description,
        string requirements) => new()
    {
        // Через навигационное свойство: у новых работодателей Id появится только после сохранения
        Employer = employer,
        CategoryId = categoryId,
        Title = title,
        City = city,
        EmploymentType = type,
        SalaryFrom = salaryFrom,
        SalaryTo = salaryTo,
        Currency = currency,
        Status = ModerationStatus.Published,
        CreatedAt = createdAt,
        Description = description,
        Requirements = requirements
    };

    private User CreateUser(string email, UserRole role)
    {
        var (hash, salt) = _hasher.Hash(DemoPassword);
        return new User { Email = email, PasswordHash = hash, PasswordSalt = salt, Role = role };
    }
}
