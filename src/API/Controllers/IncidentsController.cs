using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace sims.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public IncidentsController(AppDbContext db) => _db = db;

    // DTOs using string types
    public record CreateDto(string Severity, string? Description, string? CVE, string? SystemName);
    public record UpdateDto(string? Severity, string? Status, string? Description);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Incident>>> GetAll() =>
        Ok(await _db.Incidents.OrderByDescending(i => i.CreatedAt).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Incident>> Get(int id) =>
        await _db.Incidents.FindAsync(id) is { } e ? Ok(e) : NotFound();

    [HttpPost]
    public async Task<ActionResult<Incident>> Create(CreateDto dto)
    {
        var e = new Incident
        {
            Severity = dto.Severity ?? "low",
            Description = dto.Description ?? "",
            CVE = dto.CVE,
            SystemName = dto.SystemName
        };
        _db.Incidents.Add(e);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = e.Id }, e);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDto dto)
    {
        var e = await _db.Incidents.FindAsync(id);
        if (e is null) return NotFound();

        e.Severity = dto.Severity ?? e.Severity;
        e.Status = dto.Status ?? e.Status;
        e.Description = dto.Description ?? e.Description;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await _db.Incidents.FindAsync(id);
        if (e is null) return NotFound();
        _db.Remove(e);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
