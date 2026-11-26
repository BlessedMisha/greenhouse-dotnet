using Greenhouse.Services.DTOs;
using Greenhouse.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Greenhouse.API.Controllers;

// Помилки (404, 400, 500) обробляє ExceptionHandlingMiddleware, валідацію - FluentValidationFilter
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _service;
    private readonly ILogger<DevicesController> _logger;

    public DevicesController(IDeviceService service, ILogger<DevicesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>Список пристроїв, можна фільтрувати за назвою (?name=насос)</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeviceDto>>> GetAll([FromQuery] string? name)
        => Ok(await _service.SearchByNameAsync(name));

    /// <summary>Пристрій за Id</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DeviceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceDto>> GetById(Guid id)
    {
        var device = await _service.GetDeviceDetailsAsync(id)
                     ?? throw new Services.Exceptions.DeviceNotFoundException(id);
        return Ok(device);
    }

    /// <summary>Створення пристрою</summary>
    [HttpPost]
    [ProducesResponseType(typeof(DeviceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DeviceDto>> Create([FromBody] CreateDeviceRequest request)
    {
        var created = await _service.CreateAsync(request);
        _logger.LogInformation("Створено пристрій {DeviceId} ({Type})", created.Id, created.Type);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Повне оновлення пристрою</summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DeviceDto>> Update(Guid id, [FromBody] UpdateDeviceRequest request)
        => Ok(await _service.UpdateAsync(id, request));

    /// <summary>Зміна стану: Online / Offline / Maintenance</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<DeviceDto>> UpdateStatus(Guid id, [FromBody] SetDeviceStatusRequest request)
        => Ok(await _service.SetStatusAsync(id, request.Status));

    /// <summary>Історія вимірювань датчика (останні 50)</summary>
    [HttpGet("{id:guid}/readings")]
    public async Task<ActionResult<IEnumerable<ReadingDto>>> GetReadings(Guid id)
        => Ok(await _service.GetReadingsAsync(id));

    /// <summary>Нове вимірювання від датчика</summary>
    [HttpPost("{id:guid}/readings")]
    public async Task<ActionResult<DeviceDto>> AddReading(Guid id, [FromBody] ReadingRequest request)
        => Ok(await _service.RegisterReadingAsync(id, request));

    /// <summary>Видалення пристрою</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        _logger.LogInformation("Видалено пристрій {DeviceId}", id);
        return NoContent();
    }
}
