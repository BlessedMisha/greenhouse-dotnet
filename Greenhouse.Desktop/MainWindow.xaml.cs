using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Greenhouse.Desktop.Services;
using Greenhouse.Domain.Enums;
using Greenhouse.Domain.Models;

namespace Greenhouse.Desktop;

public partial class MainWindow : Window
{
    private readonly TestGreenhouseService _testService = new();
    private readonly ApiGreenhouseService _apiService = new("http://localhost:5080/");
    private IGreenhouseService _service;

    public MainWindow()
    {
        InitializeComponent();
        _service = _testService;
        Loaded += async (_, _) => await LoadDevicesAsync();
    }

    // Завантаження списку пристроїв без блокування вікна
    private async Task LoadDevicesAsync()
    {
        RefreshButton.IsEnabled = false;
        StatusText.Text = "Завантаження...";
        try
        {
            var devices = await _service.GetDevicesAsync();
            DeviceList.ItemsSource = devices;
            StatusText.Text = $"Завантажено пристроїв: {devices.Count}. Джерело: {_service.SourceName}";
            if (devices.Count > 0) DeviceList.SelectedIndex = 0;
        }
        catch (HttpRequestException ex)
        {
            DeviceList.ItemsSource = null;
            ShowDetails(null);
            StatusText.Text = "Помилка: сервер недоступний";
            MessageBox.Show($"Не вдалося отримати дані з сервера.\n{_service.SourceName}\n\nПричина: {ex.Message}",
                "Сервер недоступний", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (System.Text.Json.JsonException ex)
        {
            StatusText.Text = "Помилка: сервер повернув дані в неочікуваному форматі";
            MessageBox.Show($"Не вдалося розібрати відповідь сервера.\n\n{ex.Message}", "Помилка формату даних",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (TaskCanceledException)
        {
            StatusText.Text = "Помилка: сервер не відповів вчасно";
            MessageBox.Show("Сервер не відповів протягом 5 секунд.", "Тайм-аут", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            RefreshButton.IsEnabled = true;
        }
    }

    private void DeviceList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => ShowDetails(DeviceList.SelectedItem as SmartDevice);

    private void ShowDetails(SmartDevice? d)
    {
        if (d is null)
        {
            NameText.Text = "Оберіть пристрій у списку";
            IdText.Text = StatusValue.Text = LocationValue.Text = SyncValue.Text = LastValue.Text = "";
            StatusDot.Fill = Brushes.LightGray;
            HistoryGrid.ItemsSource = null;
            return;
        }
        NameText.Text = d.Name;
        IdText.Text = $"Id: {d.Id}";
        (StatusValue.Text, StatusDot.Fill) = d.CurrentStatus switch
        {
            DeviceStatus.Active => ("Працює", Brushes.ForestGreen),
            DeviceStatus.Inactive => ("Вимкнений", Brushes.Gray),
            DeviceStatus.Warning => ("Потребує уваги", Brushes.Orange),
            DeviceStatus.Critical => ("Критичний стан", Brushes.Red),
            _ => ("Невідомо", Brushes.LightGray)
        };
        LocationValue.Text = d.Location;
        SyncValue.Text = d.LastSync == default ? "ще не було" : d.LastSync.ToString("dd.MM.yyyy HH:mm");
        var last = d.History.OrderBy(h => h.Timestamp).LastOrDefault();
        LastValue.Text = last is null ? "—" : $"{last.Temperature} °C, {last.Humidity} %";
        HistoryGrid.ItemsSource = d.History.OrderByDescending(h => h.Timestamp).ToList();
        NoDataText.Visibility = d.History.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await LoadDevicesAsync();

    private async void SourceBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;
        _service = SourceBox.SelectedIndex == 0 ? _testService : _apiService;
        await LoadDevicesAsync();
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddDeviceWindow(_service) { Owner = this };
        if (dialog.ShowDialog() == true && dialog.Created is SmartDevice created)
        {
            StatusText.Text = $"Додано пристрій «{created.Name}»";
            var current = await _service.GetDevicesAsync();
            DeviceList.ItemsSource = current;
            DeviceList.SelectedItem = current.FirstOrDefault(x => x.Id == created.Id);
        }
    }
}
