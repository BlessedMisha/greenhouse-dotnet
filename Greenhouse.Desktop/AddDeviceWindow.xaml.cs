using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Windows;
using Greenhouse.Desktop.Services;
using Greenhouse.Domain.DTOs;
using Greenhouse.Domain.Models;

namespace Greenhouse.Desktop;

public partial class AddDeviceWindow : Window
{
    private readonly IGreenhouseService _service;
    public SmartDevice? Created { get; private set; }

    public AddDeviceWindow(IGreenhouseService service)
    {
        InitializeComponent();
        _service = service;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        // збираємо введені дані у DTO
        var errors = new List<string>();
        if (!int.TryParse(SignalBox.Text, out int signal))
            errors.Add("Рівень сигналу має бути цілим числом");

        var dto = new CreateDeviceDto
        {
            Name = NameBox.Text.Trim(),
            Location = LocationBox.Text.Trim(),
            SignalStrength = signal
        };

        // запускаємо перевірку атрибутів [Required], [StringLength], [Range]
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);
        errors.AddRange(results.Select(r => r.ErrorMessage ?? "Некоректне значення"));

        if (errors.Count > 0)
        {
            ErrorsText.Text = string.Join("\n", errors.Distinct().Select(x => "• " + x));
            return; // форма залишається відкритою для виправлення
        }

        try
        {
            Created = await _service.AddDeviceAsync(dto);
            DialogResult = true;
        }
        catch (HttpRequestException ex)
        {
            ErrorsText.Text = "• Не вдалося зберегти: сервер недоступний (" + ex.Message + ")";
        }
    }
}
