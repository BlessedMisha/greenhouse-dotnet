using System.Text.Json.Serialization;
using Greenhouse.Domain.Enums;

namespace Greenhouse.Services.DTOs;

// Те, що бачить клієнт (без внутрішніх деталей сутності)
public class DeviceDto
{
    [JsonPropertyName("device_id")] public Guid Id { get; set; }
    [JsonPropertyName("display_name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("type")] public string Type { get; set; } = string.Empty;
    [JsonPropertyName("location")] public string Location { get; set; } = string.Empty;
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("last_temperature")] public double? LastTemperature { get; set; }
    [JsonPropertyName("last_humidity")] public double? LastHumidity { get; set; }
    [JsonPropertyName("last_sync")] public DateTime? LastSync { get; set; }
}

public class ReadingDto
{
    [JsonPropertyName("temperature")] public double Temperature { get; set; }
    [JsonPropertyName("humidity")] public double Humidity { get; set; }
    [JsonPropertyName("recorded_at_utc")] public DateTime RecordedAt { get; set; }
}

// Запити. Правила перевірки винесено в окремі валідатори (Greenhouse.API/Validators)
public class CreateDeviceRequest
{
    public string Name { get; set; } = string.Empty;
    public DeviceType Type { get; set; }
    public string Location { get; set; } = string.Empty;
    public double? Temperature { get; set; }
    public double? Humidity { get; set; }
}

public class UpdateDeviceRequest
{
    public string Name { get; set; } = string.Empty;
    public DeviceType Type { get; set; }
    public string Location { get; set; } = string.Empty;
    public double? Temperature { get; set; }
    public double? Humidity { get; set; }
}

public class SetDeviceStatusRequest
{
    // Online - увімкнений, Offline - вимкнений, Maintenance - вимкнений на обслуговування
    public string Status { get; set; } = string.Empty;
}

public class ReadingRequest
{
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}
