# Greenhouse – система «Розумна теплиця» (.NET 9)

Навчальний проєкт з дисципліни «Розподілені .NET застосунки, веб- та хмарні сервіси».

| Проєкт | Призначення |
|---|---|
| Greenhouse.Domain | сутності, перелічення, інтерфейси |
| Greenhouse.Infrastructure | EF Core, DbContext, міграції SQLite, репозиторії |
| Greenhouse.Infrastructure.Postgres | міграції EF Core для PostgreSQL |
| Greenhouse.Services | бізнес-логіка |
| Greenhouse.API | ASP.NET Core Web API (Swagger, /health) |
| Greenhouse.Web | статичний веб-клієнт |
| Greenhouse.Desktop | WPF-клієнт |

## Розгортання на Render

* Web Service, Runtime **Docker**, Dockerfile: `Greenhouse.API/Dockerfile`, контекст – корінь репозиторію.
* Змінні середовища: `Database__Provider=Postgres`, `Database__Name=greenhouse`, `ConnectionStrings__GreenhouseDatabase=<Internal Database URL>`,
  `ASPNETCORE_ENVIRONMENT=Production`, `ASPNETCORE_URLS=http://0.0.0.0:10000`, `Cors__Origins__0=<адреса веб-клієнта>`.
* Health Check Path: `/health`. Міграції застосовуються автоматично під час запуску.
* Static Site: Publish Directory `Greenhouse.Web`.

