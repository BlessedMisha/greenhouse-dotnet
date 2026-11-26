using System.Net.Http;
using System.Net.Http.Json;
using Greenhouse.Domain.DTOs;
using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Models;

namespace Greenhouse.Desktop.Services;

// Реалізація через HTTP: звертається до Web API "Розумної теплиці"
public class ApiGreenhouseService : IGreenhouseService
{
    private readonly HttpClient _http;

    public ApiGreenhouseService(string baseAddress)
    {
        _http = new HttpClient { BaseAddress = new Uri(baseAddress), Timeout = TimeSpan.FromSeconds(5) };
    }

    public string SourceName => $"Web API ({_http.BaseAddress})";

    public async Task<List<SmartDevice>> GetDevicesAsync()
    {
        using var response = await _http.GetAsync("api/devices");
        response.EnsureSuccessStatusCode();
        var dtos = await response.Content.ReadFromJsonAsync<List<DeviceResponseDto>>() ?? new();
        return dtos.Select(ToModel).ToList();
    }

    public async Task<SmartDevice> AddDeviceAsync(CreateDeviceDto dto)
    {
        using var response = await _http.PostAsJsonAsync("api/devices", dto);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<DeviceResponseDto>()
                      ?? throw new InvalidOperationException("Сервер повернув порожню відповідь");
        return ToModel(created);
    }

    // DTO з сервера -> модель для відображення
    private static SmartDevice ToModel(DeviceResponseDto d)
    {
        var device = new SmartDevice
        {
            Id = d.Id,
            Name = d.Name,
            Location = d.Location,
            CurrentStatus = Enum.TryParse<DeviceStatus>(d.Status, out var s) ? s : DeviceStatus.Inactive,
            LastSync = d.LastSync ?? default
        };
        if (d.LastTemperature is double t && d.LastHumidity is double h)
            device.History.Add(new TelemetryData { Id = 1, Temperature = t, Humidity = h, Timestamp = d.LastSync ?? DateTime.Now, DeviceId = d.Id });
        return device;
    }
}
