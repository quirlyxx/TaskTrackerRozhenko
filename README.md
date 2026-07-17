# Task Tracker API (Роженко Олександр)

REST API для трекінгу завдань на ASP.NET Core 8 з паттернами **Repository** та **Unit of Work**, побудований за принципами чистої архітектури.

## Структура рішення

```
TaskTrackerRozhenko.sln
src/
  TaskTracker.Core/            # Domain: сутності, інтерфейси репозиторіїв
    Entities/
    Interfaces/
  TaskTracker.Infrastructure/  # Data: DbContext, репозиторії, seed
    Data/
    Repositories/
  TaskTracker.Api/             # API: контролери, DTO, middleware, DI
    Controllers/
    DTOs/
    Mapping/
    Middleware/
```

База даних: **SQLite**, файл `rozhenko_task_tracker.db` (створюється автоматично поруч із виконуваним файлом при першому запуску). Назву бази/файлу можна змінити у `appsettings.json` -> `ConnectionStrings:DefaultConnection`.

## Як запустити

Потрібен встановлений .NET 8 SDK.

```bash
# з кореня рішення
dotnet restore
dotnet run --project src/TaskTracker.Api
```

Після старту:
- Swagger UI: `http://localhost:5080/swagger`
- База даних створюється автоматично (`Database.EnsureCreated()`), одразу наповнюється тестовими даними (2 проєкти, 2 користувачі, 3 завдання, 2 призначення) — див. `SeedData.cs`.

## Як увімкнути "справжні" EF Core Migrations

За замовчуванням схема БД створюється через `EnsureCreated()`, щоб проєкт одразу працював без додаткових команд. Якщо викладач/ТЗ вимагає саме папку `Migrations` з файлами:

```bash
dotnet tool install --global dotnet-ef        # якщо ще не встановлено
cd src/TaskTracker.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../TaskTracker.Api
```

Після цього в `Program.cs` замінити виклик `SeedData.EnsureSeeded(db)` так, щоб усередині `EnsureSeeded` (файл `TaskTracker.Infrastructure/Data/SeedData.cs`) `context.Database.EnsureCreated()` було замінено на `context.Database.Migrate()`.

## Ендпоінти

| Метод | URL | Опис |
|---|---|---|
| GET  | /api/projects | список проєктів |
| POST | /api/projects | створити проєкт |
| GET  | /api/tasks | усі завдання (+ інфо про проєкт), підтримує `?status=Todo\|InProgress\|Done` |
| GET  | /api/tasks/{id} | деталі завдання (+ проєкт + виконавці) |
| POST | /api/tasks | створити завдання |
| PUT  | /api/tasks/{id} | оновити назву/опис/статус |
| DELETE | /api/tasks/{id} | видалити завдання |
| POST | /api/users | створити користувача |
| GET | /api/users | список користувачів |
| POST | /api/tasks/{taskId}/assign/{userId} | призначити виконавця |

Приклади запитів дивись у файлі `requests.http` (можна виконувати прямо з VS Code / Rider через плагін REST Client).

## Обробка помилок

`ExceptionHandlingMiddleware` ловить всі необроблені винятки та повертає стандартизований JSON:

```json
{ "status": 404, "title": "Завдання з Id '...' не знайдено.", "traceId": "..." }
```

- `NotFoundException` -> 404
- `ConflictException` -> 409 (наприклад, дублікат коду проєкту, повторне призначення виконавця)
- інші винятки -> 500
