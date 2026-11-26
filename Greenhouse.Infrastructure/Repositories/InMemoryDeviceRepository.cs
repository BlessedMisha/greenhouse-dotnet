using Greenhouse.Domain.Entities;
using Greenhouse.Domain.Interfaces;

namespace Greenhouse.Infrastructure.Repositories;

// Тимчасове сховище в оперативній пам'яті (дані зникають після перезапуску)
public class InMemoryDeviceRepository : IDeviceRepository
{
    private readonly List<GreenhouseDevice> _devices = new();
    private readonly object _lock = new();

    public Task<GreenhouseDevice?> GetByIdAsync(Guid id)
    {
        lock (_lock) return Task.FromResult(_devices.FirstOrDefault(d => d.Id == id));
    }

    public Task<IEnumerable<GreenhouseDevice>> GetAllAsync()
    {
        lock (_lock) return Task.FromResult<IEnumerable<GreenhouseDevice>>(_devices.ToList());
    }

    public Task<IEnumerable<GreenhouseDevice>> SearchByNameAsync(string name)
    {
        lock (_lock) return Task.FromResult<IEnumerable<GreenhouseDevice>>(
            _devices.Where(d => d.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList());
    }

    public Task<IEnumerable<SensorReading>> GetReadingsAsync(Guid deviceId, int take = 50)
    {
        lock (_lock) return Task.FromResult<IEnumerable<SensorReading>>(
            _devices.FirstOrDefault(d => d.Id == deviceId)?.Readings.OrderByDescending(r => r.RecordedAt).Take(take).ToList()
            ?? new List<SensorReading>());
    }

    public Task AddAsync(GreenhouseDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        lock (_lock)
        {
            // захист від повторного додавання того самого Id
            if (_devices.Any(d => d.Id == device.Id))
                throw new InvalidOperationException($"Пристрій з Id {device.Id} вже існує.");
            _devices.Add(device);
        }
        return Task.CompletedTask;
    }

    public Task UpdateAsync(GreenhouseDevice device) => Task.CompletedTask; // об'єкт уже змінено в пам'яті

    public Task<bool> DeleteAsync(Guid id)
    {
        lock (_lock) return Task.FromResult(_devices.RemoveAll(d => d.Id == id) > 0);
    }
}
