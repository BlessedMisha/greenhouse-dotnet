using Greenhouse.Domain.Enums;

namespace Greenhouse.Domain.Entities;

// Доменна сутність пристрою: стан змінюється лише через методи класу
public class GreenhouseDevice
{
    public static readonly string[] AllowedStatuses = { "Online", "Offline", "Maintenance" };

    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public DeviceType Type { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Offline";
    public bool IsEnabled => Status == "Online";

    // останні показники (для датчиків)
    public double? LastTemperature { get; private set; }
    public double? LastHumidity { get; private set; }
    public DateTime? LastReadingAt { get; private set; }
    public DateTime LastUpdated { get; private set; } = DateTime.UtcNow;

    // історія вимірювань: зв'язок "один до багатьох"
    private readonly List<SensorReading> _readings = new();
    public IReadOnlyCollection<SensorReading> Readings => _readings;

    private GreenhouseDevice() { } // для EF Core

    public GreenhouseDevice(string name, DeviceType type, string location = "")
    {
        Rename(name);
        Type = type;
        Location = (location ?? string.Empty).Trim();
        Status = "Offline"; // новий пристрій завжди вимкнений
    }

    public void Activate() => SetStatus("Online");
    public void Deactivate() => SetStatus("Offline");

    public void SetStatus(string status)
    {
        var normalized = AllowedStatuses.FirstOrDefault(s => s.Equals(status, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Недопустимий стан «{status}».", nameof(status));
        Status = normalized;
        Touch();
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва пристрою не може бути порожньою.", nameof(name));
        Name = name.Trim();
        Touch();
    }

    public void ChangeType(DeviceType type) { Type = type; Touch(); }

    public void Relocate(string location) { Location = (location ?? string.Empty).Trim(); Touch(); }

    public void RegisterReading(double temperature, double humidity, DateTime at)
    {
        if (Type != DeviceType.Sensor)
            throw new InvalidOperationException("Показники можна записувати лише для датчиків.");
        LastTemperature = temperature;
        LastHumidity = humidity;
        LastReadingAt = at;
        _readings.Add(new SensorReading(Id, temperature, humidity, at.ToUniversalTime()));
        Touch();
    }

    private void Touch() => LastUpdated = DateTime.UtcNow;
}
