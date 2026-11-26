namespace Greenhouse.Domain.Entities;

// Один запис історії вимірювань датчика
public class SensorReading
{
    public long Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public double Temperature { get; private set; }
    public double Humidity { get; private set; }
    public DateTime RecordedAt { get; private set; }   // UTC

    private SensorReading() { } // для EF Core

    public SensorReading(Guid deviceId, double temperature, double humidity, DateTime recordedAtUtc)
    {
        DeviceId = deviceId;
        Temperature = temperature;
        Humidity = humidity;
        RecordedAt = recordedAtUtc;
    }
}
