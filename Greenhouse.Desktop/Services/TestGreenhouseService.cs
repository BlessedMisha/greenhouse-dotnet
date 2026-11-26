using Greenhouse.Domain.DTOs;
using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Models;

namespace Greenhouse.Desktop.Services;

// Тестова реалізація: дані задані в коді, лише для перевірки інтерфейсу
public class TestGreenhouseService : IGreenhouseService
{
    private readonly List<SmartDevice> _devices = new();

    public string SourceName => "тестові дані (задані в коді)";

    public TestGreenhouseService()
    {
        var day = DateTime.Today;

        var t1 = new SmartDevice { Name = "Датчик температури, сектор 1", Location = "Грядка №1", SignalStrength = 92, CurrentStatus = DeviceStatus.Active };
        t1.AddReading(19.8, 66, day.AddHours(7));
        t1.AddReading(22.4, 61, day.AddHours(10));
        t1.AddReading(24.9, 57, day.AddHours(13));

        var h2 = new SmartDevice { Name = "Датчик вологості, сектор 2", Location = "Сектор 2", SignalStrength = 34, CurrentStatus = DeviceStatus.Warning };
        h2.AddReading(21.0, 38, day.AddHours(8));
        h2.AddReading(23.6, 31, day.AddHours(12));

        var v3 = new SmartDevice { Name = "Контролер вентиляції", Location = "Дах, кватирки", SignalStrength = 78, CurrentStatus = DeviceStatus.Inactive };

        var c4 = new SmartDevice { Name = "Датчик ґрунту, розсада", Location = "Стелаж B", SignalStrength = 5, CurrentStatus = DeviceStatus.Critical };
        c4.AddReading(18.2, 12, day.AddHours(-20));

        _devices.AddRange(new[] { t1, h2, v3, c4 });
    }

    public async Task<List<SmartDevice>> GetDevicesAsync()
    {
        await Task.Delay(300); // імітація затримки, щоб перевірити напис "Завантаження..."
        return _devices.ToList();
    }

    public Task<SmartDevice> AddDeviceAsync(CreateDeviceDto dto)
    {
        var device = new SmartDevice
        {
            Name = dto.Name.Trim(),
            Location = dto.Location.Trim(),
            SignalStrength = dto.SignalStrength,
            CurrentStatus = DeviceStatus.Inactive,
            LastSync = DateTime.Now
        };
        _devices.Add(device);
        return Task.FromResult(device);
    }
}
