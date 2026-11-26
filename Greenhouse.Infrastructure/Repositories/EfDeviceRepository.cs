using Greenhouse.Domain.Entities;
using Greenhouse.Domain.Interfaces;
using Greenhouse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Greenhouse.Infrastructure.Repositories;

// Репозиторій з постійним зберіганням (SQLite через EF Core)
public class EfDeviceRepository : IDeviceRepository
{
    private readonly GreenhouseDbContext _db;
    public EfDeviceRepository(GreenhouseDbContext db) => _db = db;

    // Read: з відстеженням змін, бо після отримання сутність може змінюватися
    public Task<GreenhouseDevice?> GetByIdAsync(Guid id) => _db.Devices.FirstOrDefaultAsync(d => d.Id == id);

    // Read: лише читання -> AsNoTracking (менше пам'яті, швидше)
    public async Task<IEnumerable<GreenhouseDevice>> GetAllAsync()
        => await _db.Devices.AsNoTracking().OrderBy(d => d.Name).ToListAsync();

    // фільтрація на стороні БД (LIKE), а не в пам'яті
    public async Task<IEnumerable<GreenhouseDevice>> SearchByNameAsync(string name)
        => await _db.Devices.AsNoTracking()
            .Where(d => EF.Functions.Like(d.Name, $"%{name}%"))
            .OrderBy(d => d.Name).ToListAsync();

    public async Task<IEnumerable<SensorReading>> GetReadingsAsync(Guid deviceId, int take = 50)
        => await _db.SensorReadings.AsNoTracking()
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.RecordedAt).Take(take).ToListAsync();

    // Create
    public async Task AddAsync(GreenhouseDevice device)
    {
        if (await _db.Devices.AnyAsync(d => d.Id == device.Id))
            throw new InvalidOperationException($"Пристрій з Id {device.Id} вже існує.");
        _db.Devices.Add(device);
        await _db.SaveChangesAsync();
    }

    // Update
    public async Task UpdateAsync(GreenhouseDevice device)
    {
        if (_db.Entry(device).State == EntityState.Detached) _db.Devices.Update(device);
        await _db.SaveChangesAsync();
    }

    // Delete (історія видаляється каскадно на рівні БД)
    public async Task<bool> DeleteAsync(Guid id)
        => await _db.Devices.Where(d => d.Id == id).ExecuteDeleteAsync() > 0;
}
