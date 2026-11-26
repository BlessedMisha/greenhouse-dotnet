using Greenhouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Greenhouse.Infrastructure.Data.Configurations;

public class GreenhouseDeviceConfiguration : IEntityTypeConfiguration<GreenhouseDevice>
{
    public void Configure(EntityTypeBuilder<GreenhouseDevice> e)
    {
        e.ToTable("Devices", t =>
        {
            // цілісність даних на рівні БД: навіть оминувши API, некоректне значення не запишеться
            t.HasCheckConstraint("CK_Devices_Status", "\"Status\" IN ('Online','Offline','Maintenance')");
            t.HasCheckConstraint("CK_Devices_Humidity", "\"Humidity\" IS NULL OR (\"Humidity\" BETWEEN 0 AND 100)");
            t.HasCheckConstraint("CK_Devices_Temperature", "\"Temperature\" IS NULL OR (\"Temperature\" BETWEEN -50 AND 100)");
        });

        e.HasKey(d => d.Id);
        e.Property(d => d.Name).IsRequired().HasMaxLength(100);
        e.Property(d => d.Location).HasMaxLength(100).HasDefaultValue("");
        e.Property(d => d.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
        e.Property(d => d.Status).HasMaxLength(50).HasDefaultValue("Offline").IsRequired();
        e.Property(d => d.LastTemperature).HasColumnName("Temperature").HasPrecision(5, 2);
        e.Property(d => d.LastHumidity).HasColumnName("Humidity").HasPrecision(5, 2);
        e.Property(d => d.LastUpdated).IsRequired();
        e.Ignore(d => d.IsEnabled);              // обчислюється зі Status, у БД не зберігається

        e.HasIndex(d => d.Name);                 // пошук за назвою

        e.HasMany(d => d.Readings)
         .WithOne()
         .HasForeignKey(r => r.DeviceId)
         .OnDelete(DeleteBehavior.Cascade);      // видалення пристрою видаляє його історію
        e.Navigation(d => d.Readings).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class SensorReadingConfiguration : IEntityTypeConfiguration<SensorReading>
{
    public void Configure(EntityTypeBuilder<SensorReading> e)
    {
        e.ToTable("SensorReadings", t =>
        {
            t.HasCheckConstraint("CK_Readings_Humidity", "\"Humidity\" BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_Readings_Temperature", "\"Temperature\" BETWEEN -50 AND 100");
        });
        e.HasKey(r => r.Id);
        e.Property(r => r.Id).ValueGeneratedOnAdd();
        e.Property(r => r.Temperature).HasPrecision(5, 2);
        e.Property(r => r.Humidity).HasPrecision(5, 2);
        e.Property(r => r.RecordedAt).IsRequired();
        e.HasIndex(r => new { r.DeviceId, r.RecordedAt }); // швидка вибірка історії пристрою за часом
    }
}
