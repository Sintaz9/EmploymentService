# Служба занятости

Курсовой проект по дисциплине «Объектно-ориентированные технологии программирования и стандарты проектирования».

Настольное приложение на C# / WPF (.NET 8, MVVM) для соискателей, работодателей и администратора.

## Запуск

1. Visual Studio 2022 с рабочими нагрузками «Разработка классических приложений .NET» и «Хранение и обработка данных» (в неё входит SQL Server LocalDB).
2. Открыть `EmploymentService.sln`.
3. Назначить запускаемым проектом `EmploymentService.UI` (ПКМ → «Назначить в качестве запускаемого проекта»).
4. F5. База данных `EmploymentServiceDb` создаётся автоматически при первом запуске (миграции EF Core).

Строка подключения — в `EmploymentService.UI/appsettings.json`.

### Демо-учётные записи (пароль `admin123`)

| Роль | Email |
|---|---|
| Администратор | admin@employment.by |
| Работодатель | hr@techsoft.by |
| Соискатель | ivanov@mail.by |

## Структура решения

| Проект | Назначение |
|---|---|
| `EmploymentService.Domain` | Сущности, перечисления, интерфейсы репозиториев и Unit of Work |
| `EmploymentService.Data` | EF Core: `AppDbContext`, конфигурации таблиц, репозитории, миграции |
| `EmploymentService.Services` | Бизнес-логика: авторизация, хэширование паролей, сессия, сводка |
| `EmploymentService.UI` | WPF: представления (Views), модели представлений (ViewModels), навигация, стили |

Слой `Services` зависит только от интерфейсов `Domain`, поэтому источник данных можно заменить без изменения бизнес-логики.

## Паттерны проектирования

- **MVVM** — представления связаны с моделями представлений только через привязки (CommunityToolkit.Mvvm).
- **Repository** и **Unit of Work** — доступ к данным (`IRepository<T>`, `IUnitOfWork`).
- **Фабрика** — `UnitOfWorkFactory` создаёт единицу работы на операцию, `TabFactory` формирует набор вкладок по роли.
- **Внедрение зависимостей** — `Microsoft.Extensions.DependencyInjection`, настройка в `App.xaml.cs`.

## Новая миграция

В консоли диспетчера пакетов (Средства → Диспетчер пакетов NuGet):

```
Add-Migration ИмяМиграции -Project EmploymentService.Data -StartupProject EmploymentService.Data
```
