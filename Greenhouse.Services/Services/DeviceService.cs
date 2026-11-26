using Greenhouse.Domain.Entities;
using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Interfaces;
using Greenhouse.Services.DTOs;
using Greenhouse.Services.Exceptions;
using Greenhouse.Services.Interfaces;

namespace Greenhouse.Services.Services;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _repository;

    public DeviceService(IDeviceRepository repository) => _repository = repository;

    public async Task<DeviceDto?> GetDeviceDetailsAsync(Guid id)
    {
        var device = await _repository.GetByIdAsync(id);
        return device is null ? null : MapToDto(device);
    }

    public async Task<IEnumerable<DeviceDto>> GetAllAsync()
        => (await _repository.GetAllAsync()).Select(MapToDto).ToList();

    // порожній запит -> усі пристрої; інакше фільтр виконує сховище
    public async Task<IEnumerable<DeviceDto>> SearchByNameAsync(string? query)
    {
        var devices = string.IsNullOrWhiteSpace(query)
            ? await _repository.GetAllAsync()
            : await _repository.SearchByNameAsync(query.Trim());
        return devices.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<ReadingDto>> GetReadingsAsync(Guid id)
    {
        _ = await _repository.GetByIdAsync(id) ?? throw new DeviceNotFoundException(id);
        return (await _repository.GetReadingsAsync(id))
            .Select(r => new ReadingDto { Temperature = r.Temperature, Humidity = r.Humidity, RecordedAt = r.RecordedAt })
            .ToList();
    }

    public async Task<DeviceDto> CreateAsync(CreateDeviceRequest request)
    {
        var device = new GreenhouseDevice(request.Name, request.Type, request.Location);
        if (request.Temperature is double t && request.Humidity is double h && device.Type == DeviceType.Sensor)
            device.RegisterReading(t, h, DateTime.Now);
        await _repository.AddAsync(device);
        return MapToDto(device);
    }

    public async Task<DeviceDto> UpdateAsync(Guid id, UpdateDeviceRequest request)
    {
        var device = await _repository.GetByIdAsync(id) ?? throw new DeviceNotFoundException(id);
        device.Rename(request.Name);
        device.ChangeType(request.Type);
        device.Relocate(request.Location);
        if (request.Temperature is double t && request.Humidity is double h && device.Type == DeviceType.Sensor)
            device.RegisterReading(t, h, DateTime.Now);
        await _repository.UpdateAsync(device);
        return MapToDto(device);
    }

    public async Task<DeviceDto> SetStatusAsync(Guid id, string status)
    {
        var device = await _repository.GetByIdAsync(id) ?? throw new DeviceNotFoundException(id);
        device.SetStatus(status);
        await _repository.UpdateAsync(device);
        return MapToDto(device);
    }

    public async Task<DeviceDto> RegisterReadingAsync(Guid id, ReadingRequest reading)
    {
        var device = await _repository.GetByIdAsync(id) ?? throw new DeviceNotFoundException(id);
        device.RegisterReading(reading.Temperature, reading.Humidity, DateTime.Now);
        await _repository.UpdateAsync(device);
        return MapToDto(device);
    }

    public async Task DeleteAsync(Guid id)
    {
        if (!await _repository.DeleteAsync(id)) throw new DeviceNotFoundException(id);
    }

    // мапінг зібраний в одному місці
    private static DeviceDto MapToDto(GreenhouseDevice d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Type = d.Type.ToString(),
        Location = d.Location,
        Status = d.Status,
        LastTemperature = d.LastTemperature,
        LastHumidity = d.LastHumidity,
        LastSync = d.LastReadingAt
    };
}
