using Greenhouse.Domain.Enums;

namespace Greenhouse.Domain.Models;

// Пристрій (датчик) у теплиці
public class SmartDevice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;   // де встановлено: "Грядка №1", "Сектор B"
    public int SignalStrength { get; set; }
    public DeviceStatus CurrentStatus { get; set; } = DeviceStatus.Inactive;
    public DateTime LastSync { get; set; }

    // зв'язок "один до багатьох": один пристрій -> багато вимірювань
    public List<TelemetryData> History { get; set; } = new();

    // додає нове вимірювання і оновлює час останньої синхронізації
    public void AddReading(double temperature, double humidity, DateTime timestamp)
    {
        History.Add(new TelemetryData
        {
            Id = History.Count + 1,
            Temperature = temperature,
            Humidity = humidity,
            Timestamp = timestamp,
            DeviceId = Id
        });
        LastSync = timestamp;
    }
}
