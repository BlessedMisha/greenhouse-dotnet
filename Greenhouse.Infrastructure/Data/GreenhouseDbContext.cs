using Greenhouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Greenhouse.Infrastructure.Data;

public sealed class GreenhouseDbContext : DbContext
{
    public GreenhouseDbContext(DbContextOptions<GreenhouseDbContext> options) : base(options) { }

    public DbSet<GreenhouseDevice> Devices => Set<GreenhouseDevice>();
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // підхоплює всі класи IEntityTypeConfiguration з папки Configurations (Fluent API)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GreenhouseDbContext).Assembly);
    }
}
