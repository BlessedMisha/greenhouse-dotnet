namespace Greenhouse.Domain.Models;

// Одне вимірювання, отримане від пристрою
public class TelemetryData
{
    public long Id { get; set; }
    public double Temperature { get; set; }   // °C
    public double Humidity { get; set; }      // %
    public DateTime Timestamp { get; set; }

    // якому пристрою належить запис
    public Guid DeviceId { get; set; }
}
