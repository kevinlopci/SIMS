using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;            // ← needed for JWT claim extraction
using Microsoft.AspNetCore.Authorization; // ← needed for [Authorize]

namespace sims.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public IncidentsController(AppDbContext db) => _db = db;

    // DTOs
    public record CreateDto(
        string? Severity,
        string? Description,
        string? CVE,
        string? SystemName
    );

    public record UpdateDto(string? Severity, string? Status, string? Description);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Incident>>> GetAll() =>
        Ok(await _db.Incidents.OrderByDescending(i => i.CreatedAt).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Incident>> Get(int id) =>
        await _db.Incidents.FindAsync(id) is { } e ? Ok(e) : NotFound();

    // --- CHANGED: reporter comes from JWT; no manual reporter id ---
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Incident>> Create([FromBody] CreateDto dto)
    {
        // get user id from JWT (prefer NameIdentifier; fallback to "sub")
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) 
                   ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrWhiteSpace(idClaim) || !int.TryParse(idClaim, out var reporterId))
            return Unauthorized(new { error = "Missing or invalid user id claim in token." });

        // optional: ensure user exists & is active
        var exists = await _db.Users.AnyAsync(u => u.Id == reporterId && u.IsActive);
        if (!exists) return Unauthorized(new { error = "User not found or inactive." });

        var incident = new Incident
        {
            ReporterUserId = reporterId,
            Severity = dto.Severity ?? "low",
            Description = dto.Description ?? "",
            CVE = dto.CVE,
            SystemName = dto.SystemName
        };

        _db.Incidents.Add(incident);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = incident.Id }, incident);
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

    // PATCH /api/incidents/{id}
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchDto dto)
    {
        var e = await _db.Incidents.FindAsync(id);
        if (e is null) return NotFound();

        // apply only provided fields
        if (dto.Severity is not null)      e.Severity    = dto.Severity;
        if (dto.Status is not null)        e.Status      = dto.Status;
        if (dto.Description is not null)   e.Description = dto.Description;
        if (dto.CVE is not null)           e.CVE         = dto.CVE;
        if (dto.SystemName is not null)    e.SystemName  = dto.SystemName;
        if (dto.HandlerUserId.HasValue)    e.HandlerUserId = dto.HandlerUserId;

        e.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DTO for PATCH
    public record PatchDto(
        string? Severity,
        string? Status,
        string? Description,
        string? CVE,
        string? SystemName,
        int? HandlerUserId
    );

    // PATCH /api/incidents/{id}/close
    [HttpPatch("{id:int}/close")]
    public async Task<IActionResult> Close(int id)
    {
        var e = await _db.Incidents.FindAsync(id);
        if (e is null) return NotFound();

        e.Status    = "closed";
        e.ClosedAt  = DateTime.UtcNow;
        e.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // POST /api/incidents/{id}/escalate
    [HttpPost("{id:int}/escalate")]
    public async Task<IActionResult> Escalate(int id)
    {
        var e = await _db.Incidents.FindAsync(id);
        if (e is null) return NotFound();

        e.EscalationLevel += 1; // simple escalate rule
        e.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}