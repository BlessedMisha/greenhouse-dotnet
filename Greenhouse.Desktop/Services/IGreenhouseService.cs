using Greenhouse.Domain.DTOs;
using Greenhouse.Domain.Models;

namespace Greenhouse.Desktop.Services;

// Операції з даними, які потрібні вікну. Вікно не знає, звідки беруться дані.
public interface IGreenhouseService
{
    string SourceName { get; }
    Task<List<SmartDevice>> GetDevicesAsync();
    Task<SmartDevice> AddDeviceAsync(CreateDeviceDto dto);
}
