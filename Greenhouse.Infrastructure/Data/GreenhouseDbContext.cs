using Greenhouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Greenhouse.Infrastructure.Data;

public sealed class GreenhouseDbContext : DbContext
{
    public GreenhouseDbContext(DbContextOptions<GreenhouseDbContext> options) : base(options) { }

    // ЛР7: у PostgreSQL таблиці застосунку лежать в окремій схемі,
    // щоб не перетинатися з іншими таблицями спільної бази
    public const string PostgresSchema = "greenhouse";

    public DbSet<GreenhouseDevice> Devices => Set<GreenhouseDevice>();
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        if (Database.IsNpgsql()) modelBuilder.HasDefaultSchema(PostgresSchema);
        // підхоплює всі класи IEntityTypeConfiguration з папки Configurations (Fluent API)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GreenhouseDbContext).Assembly);
    }
}
