using Greenhouse.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Greenhouse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClimateController : ControllerBase
{
    private readonly IClimateControlService _climate;
    public ClimateController(IClimateControlService climate) => _climate = climate;

    /// <summary>Застосувати правила поливу та вентиляції</summary>
    [HttpPost("apply")]
    public async Task<ActionResult<IEnumerable<string>>> Apply() => Ok(await _climate.ApplyRulesAsync());
}
