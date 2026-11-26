using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Greenhouse.API.Filters;
using Greenhouse.API.Middleware;
using Greenhouse.API.Validators;
using Greenhouse.Domain.Entities;
using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Interfaces;
using Greenhouse.Infrastructure.Data;
using Greenhouse.Infrastructure.Repositories;
using Greenhouse.Services.Interfaces;
using Greenhouse.Services.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- Журналювання: консоль з часом і категорією (у хмарі перехоплюється платформою)
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o => { o.TimestampFormat = "HH:mm:ss "; o.SingleLine = true; });

// --- Контролери, валідація
builder.Services.AddControllers(o => o.Filters.Add<FluentValidationFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddValidatorsFromAssemblyContaining<CreateDeviceRequestValidator>();

// --- Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Greenhouse API", Version = "v1", Description = "REST API системи «Розумна теплиця»" });
    var xml = Path.Combine(AppContext.BaseDirectory, "Greenhouse.API.xml");
    if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

// --- База даних: рядок підключення лише з конфігурації (appsettings / змінні середовища)
var connectionString = builder.Configuration.GetConnectionString("GreenhouseDatabase")
    ?? throw new InvalidOperationException("Не налаштовано рядок підключення GreenhouseDatabase.");
// ЛР7: провайдер обирається конфігурацією Database:Provider (локально Sqlite, у Render – Postgres).
// Міграції PostgreSQL лежать в окремому проєкті Greenhouse.Infrastructure.Postgres,
// бо SQL-схема для кожного провайдера генерується своя.
var provider = builder.Configuration.GetValue("Database:Provider", "Sqlite")!;
var usePostgres = provider.Equals("Postgres", StringComparison.OrdinalIgnoreCase);
if (usePostgres)
{
    // Render видає адресу у вигляді postgres://user:password@host:port/db – перетворюємо у формат Npgsql
    connectionString = PostgresUrl.ToNpgsql(connectionString);
    // DateTime без явного UTC (як у початкових даних) зберігаємо як timestamp without time zone
    AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    // таблиці та історія міграцій – в окремій схемі greenhouse
    builder.Services.AddDbContext<GreenhouseDbContext>(o =>
        o.UseNpgsql(connectionString, x => x
            .MigrationsAssembly("Greenhouse.Infrastructure.Postgres")
            .MigrationsHistoryTable("__EFMigrationsHistory", GreenhouseDbContext.PostgresSchema)));
}
else
{
    builder.Services.AddDbContext<GreenhouseDbContext>(o => o.UseSqlite(connectionString));
}

// ЛР7: CORS для клієнтської частини, розгорнутої на іншому домені (список доменів – у конфігурації)
var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
{
    if (corsOrigins.Length > 0) p.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
}));

// --- DI шарів
builder.Services.AddScoped<IDeviceRepository, EfDeviceRepository>();
builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<IClimateControlService, ClimateControlService>();

// --- Health checks: live (сам застосунок) і ready (застосунок + БД)
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })
    .AddDbContextCheck<GreenhouseDbContext>("database", tags: new[] { "ready" });

// --- За проксі хмарної платформи (HTTPS термінується на балансувальнику)
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownNetworks.Clear(); o.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors();
if (!app.Environment.IsDevelopment()) app.UseHsts();

if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Greenhouse API v1"));
}

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

static Task WriteHealth(HttpContext ctx, HealthReport report)
{
    ctx.Response.ContentType = "application/json";
    var body = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(e => new { name = e.Key, status = e.Value.Status.ToString() }) // без технічних деталей
    };
    return ctx.Response.WriteAsync(JsonSerializer.Serialize(body));
}
app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = WriteHealth });
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = c => c.Tags.Contains("live"), ResponseWriter = WriteHealth });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready"), ResponseWriter = WriteHealth });

// --- Міграції та початкові дані при першому запуску
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GreenhouseDbContext>();
    var pending = db.Database.GetPendingMigrations().ToList();
    app.Logger.LogInformation("Провайдер БД: {Provider}. Незастосованих міграцій: {Count} {List}",
        db.Database.ProviderName, pending.Count, string.Join(", ", pending));
    db.Database.Migrate();
    app.Logger.LogInformation("Міграції EF Core застосовано. Поточна міграція: {Last}",
        db.Database.GetAppliedMigrations().LastOrDefault());

    // ЛР7: виводимо в журнал структуру таблиць схеми greenhouse, щоб підтвердити актуальність схеми БД у хмарі
    if (usePostgres)
    {
        var columns = db.Database.SqlQueryRaw<string>(
            "SELECT table_name || '.' || column_name || ' : ' || data_type AS \"Value\" " +
            "FROM information_schema.columns WHERE table_schema = 'greenhouse' " +
            "ORDER BY table_name, ordinal_position").ToList();
        app.Logger.LogInformation("Структура схеми greenhouse ({Count} колонок):\n{Columns}",
            columns.Count, string.Join("\n", columns));
    }
    if (!db.Devices.Any())
    {
        var soil = new GreenhouseDevice("Датчик вологості ґрунту, грядка 1", DeviceType.Sensor, "Грядка №1");
        soil.Activate(); soil.RegisterReading(24.5, 17, DateTime.Now);
        var air = new GreenhouseDevice("Датчик температури повітря", DeviceType.Sensor, "Центр теплиці");
        air.Activate(); air.RegisterReading(27.8, 55, DateTime.Now);
        db.Devices.AddRange(soil, air,
            new GreenhouseDevice("Насос поливу, сектор A", DeviceType.Actuator, "Сектор A"),
            new GreenhouseDevice("Вентилятор даху", DeviceType.Actuator, "Дах"));
        db.SaveChanges();
        app.Logger.LogInformation("Базу даних заповнено початковими пристроями");
    }
}

app.Logger.LogInformation("Greenhouse.API запущено. Середовище: {Env}", app.Environment.EnvironmentName);
app.Run();
