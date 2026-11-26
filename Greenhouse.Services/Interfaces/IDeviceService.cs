using Greenhouse.Services.DTOs;

namespace Greenhouse.Services.Interfaces;

public interface IDeviceService
{
    Task<DeviceDto?> GetDeviceDetailsAsync(Guid id);
    Task<IEnumerable<DeviceDto>> GetAllAsync();
    Task<IEnumerable<DeviceDto>> SearchByNameAsync(string? query);
    Task<IEnumerable<ReadingDto>> GetReadingsAsync(Guid id);
    Task<DeviceDto> CreateAsync(CreateDeviceRequest request);
    Task<DeviceDto> UpdateAsync(Guid id, UpdateDeviceRequest request);
    Task<DeviceDto> SetStatusAsync(Guid id, string status);
    Task<DeviceDto> RegisterReadingAsync(Guid id, ReadingRequest reading);
    Task DeleteAsync(Guid id);
}

public interface IClimateControlService
{
    // перевіряє показники датчиків і вмикає/вимикає виконавчі пристрої
    Task<IReadOnlyList<string>> ApplyRulesAsync();
}
