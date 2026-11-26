namespace Greenhouse.Services.Exceptions;

public class DeviceNotFoundException : Exception
{
    public Guid DeviceId { get; }
    public DeviceNotFoundException(Guid id) : base($"Пристрій з Id {id} не знайдено.") => DeviceId = id;
}
