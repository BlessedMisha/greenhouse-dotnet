using System.Text.Json.Serialization;

namespace Greenhouse.Domain.DTOs;

// Дані, які повертаються клієнту
public class DeviceResponseDto
{
    [JsonPropertyName("device_id")]
    public Guid Id { get; set; }

    [JsonPropertyName("display_name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("last_temperature")]
    public double? LastTemperature { get; set; }

    [JsonPropertyName("last_humidity")]
    public double? LastHumidity { get; set; }

    [JsonPropertyName("last_sync")]
    public DateTime? LastSync { get; set; }   // null, якщо пристрій ще не передавав даних
}
