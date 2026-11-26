using System.ComponentModel.DataAnnotations;

namespace Greenhouse.Domain.DTOs;

// Дані, які клієнт надсилає для реєстрації нового пристрою
public class CreateDeviceDto
{
    [Required(ErrorMessage = "Назва є обов'язковою")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Назва має бути від 5 до 100 символів")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть місце встановлення")]
    public string Location { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Рівень сигналу має бути від 0 до 100")]
    public int SignalStrength { get; set; }
}
