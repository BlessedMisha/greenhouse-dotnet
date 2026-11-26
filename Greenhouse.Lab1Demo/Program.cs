using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Greenhouse.Domain.DTOs;
using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Models;

Console.OutputEncoding = Encoding.UTF8;

// 1. Перевірка вхідних DTO (валідний і невалідний варіант)
var dtos = new[]
{
    new CreateDeviceDto { Name = "Датчик біля грядки №1", Location = "Сектор A", SignalStrength = 87 },
    new CreateDeviceDto { Name = "Д1", Location = "", SignalStrength = 150 }
};

foreach (var dto in dtos)
{
    var errors = new List<ValidationResult>();
    bool ok = Validator.TryValidateObject(dto, new ValidationContext(dto), errors, validateAllProperties: true);
    Console.WriteLine($"DTO \"{dto.Name}\": {(ok ? "валідний" : "НЕвалідний")}");
    foreach (var e in errors) Console.WriteLine($"   - {e.ErrorMessage}");
}

// 2. Створення пристрою з валідного DTO та додавання вимірювань
var input = dtos[0];
var device = new SmartDevice
{
    Name = input.Name,
    Location = input.Location,
    SignalStrength = input.SignalStrength,
    CurrentStatus = DeviceStatus.Active
};
var start = new DateTime(2026, 11, 26, 8, 0, 0);
device.AddReading(21.4, 63.0, start);
device.AddReading(23.1, 58.5, start.AddHours(2));
device.AddReading(25.8, 52.2, start.AddHours(4));

Console.WriteLine();
Console.WriteLine($"Пристрій: {device.Name} ({device.Id})");
Console.WriteLine($"Статус: {device.CurrentStatus}, вимірювань: {device.History.Count}");
foreach (var t in device.History)
    Console.WriteLine($"   #{t.Id} {t.Timestamp:HH:mm}  t={t.Temperature} °C  h={t.Humidity} %  DeviceId збігається: {t.DeviceId == device.Id}");

// 3. Формування відповіді клієнту у JSON
var last = device.History.Last();
var response = new DeviceResponseDto
{
    Id = device.Id, Name = device.Name, Location = device.Location,
    Status = device.CurrentStatus.ToString(),
    LastTemperature = last.Temperature, LastHumidity = last.Humidity, LastSync = device.LastSync
};
var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
});
Console.WriteLine();
Console.WriteLine("JSON-відповідь клієнту:");
Console.WriteLine(json);
