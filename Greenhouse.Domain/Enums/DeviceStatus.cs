namespace Greenhouse.Domain.Enums;

// Можливі стани пристрою в теплиці
public enum DeviceStatus
{
    Active,     // пристрій працює
    Inactive,   // пристрій вимкнено
    Warning,    // потребує уваги (наприклад, слабкий сигнал)
    Critical    // критична помилка, дані не надходять
}
