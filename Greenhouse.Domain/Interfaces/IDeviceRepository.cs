using Greenhouse.Domain.Entities;

namespace Greenhouse.Domain.Interfaces;

// Контракт сховища: ЩО можна робити з пристроями, без деталей ЯК саме
public interface IDeviceRepository
{
    Task<GreenhouseDevice?> GetByIdAsync(Guid id);
    Task<IEnumerable<GreenhouseDevice>> GetAllAsync();
    Task<IEnumerable<GreenhouseDevice>> SearchByNameAsync(string name);
    Task<IEnumerable<SensorReading>> GetReadingsAsync(Guid deviceId, int take = 50);
    Task AddAsync(GreenhouseDevice device);
    Task UpdateAsync(GreenhouseDevice device);
    Task<bool> DeleteAsync(Guid id);
}
