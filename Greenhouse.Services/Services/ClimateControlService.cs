using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Interfaces;
using Greenhouse.Services.Interfaces;

namespace Greenhouse.Services.Services;

// Бізнес-правила теплиці: полив і вентиляція на основі показників датчиків
public class ClimateControlService : IClimateControlService
{
    public const double MinHumidity = 20;      // % вологості ґрунту, нижче -> полив
    public const double MaxTemperature = 30;   // °C, вище -> вентиляція

    private readonly IDeviceRepository _repository;
    public ClimateControlService(IDeviceRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<string>> ApplyRulesAsync()
    {
        var log = new List<string>();
        var devices = (await _repository.GetAllAsync()).ToList();
        var sensors = devices.Where(d => d.Type == DeviceType.Sensor && d.LastReadingAt != null).ToList();
        var pumps = devices.Where(d => d.Type == DeviceType.Actuator && d.Name.Contains("насос", StringComparison.OrdinalIgnoreCase)).ToList();
        var fans = devices.Where(d => d.Type == DeviceType.Actuator && d.Name.Contains("вентил", StringComparison.OrdinalIgnoreCase)).ToList();

        bool tooDry = sensors.Any(s => s.LastHumidity < MinHumidity);
        bool tooHot = sensors.Any(s => s.LastTemperature > MaxTemperature);

        foreach (var p in pumps)
        {
            if (tooDry && !p.IsEnabled) { p.Activate(); log.Add($"Вологість < {MinHumidity}% -> увімкнено «{p.Name}»"); }
            else if (!tooDry && p.IsEnabled) { p.Deactivate(); log.Add($"Вологість у нормі -> вимкнено «{p.Name}»"); }
            await _repository.UpdateAsync(p);
        }
        foreach (var f in fans)
        {
            if (tooHot && !f.IsEnabled) { f.Activate(); log.Add($"Температура > {MaxTemperature} °C -> увімкнено «{f.Name}»"); }
            else if (!tooHot && f.IsEnabled) { f.Deactivate(); log.Add($"Температура в нормі -> вимкнено «{f.Name}»"); }
            await _repository.UpdateAsync(f);
        }
        if (log.Count == 0) log.Add("Змін не потрібно: показники в межах норми");
        return log;
    }
}
