using API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers;

[ApiController]
[Route("api/logs")]
public class LogsController : ControllerBase
{
    private readonly ILogService _log;
    public LogsController(ILogService log) { _log = log; }

    [Authorize(Roles = "Admin,admin")]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int count = 100)
    {
        var raw = await _log.GetRecentRawAsync(Math.Clamp(count, 1, 1000));
        // if you stored JSON strings, return them as objects:
        var docs = raw.Select(API.Services.LogEntry.FromJson).ToArray();
        return Ok(docs);
    }
}