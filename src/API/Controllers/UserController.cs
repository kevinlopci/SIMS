using API.Models;
using API.Services;
using BCrypt.Net;
using Infrastructure;
using Microsoft.AspNetCore.Authorization;     // add this
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
   private readonly ILogService _log;
public UsersController(AppDbContext db, ILogService log) { _db = db; _log = log; }

[Authorize(Roles="Admin,admin")]
[HttpPost]
public async Task<ActionResult<UserViewDto>> Create(CreateUserDto dto)
{
    if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
        return Conflict("Username already exists");

    var user = new User { Username = dto.Username, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                          Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role, IsActive = true };

    _db.Users.Add(user);
    await _db.SaveChangesAsync();

    await _log.LogAsync("Info", $"User created: '{user.Username}' (role={user.Role})", relatedUserId: user.Id);

    return CreatedAtAction(nameof(GetById),
        new { id = user.Id },
        new UserViewDto(user.Id, user.Username, user.Role, user.IsActive));
}

[Authorize(Roles="Admin,admin")]
[HttpPatch("{id:int}/disable")]
public async Task<IActionResult> Disable(int id)
{
    var u = await _db.Users.FindAsync(id);
    if (u is null) return NotFound();

    if (!u.IsActive)
    {
        await _log.LogAsync("Info", $"Disable requested but already inactive: '{u.Username}'", relatedUserId: u.Id);
        return NoContent();
    }

    u.IsActive = false;
    await _db.SaveChangesAsync();
    await _log.LogAsync("Warning", $"User disabled: '{u.Username}'", relatedUserId: u.Id);
    return NoContent();
}

[Authorize]
[HttpGet("{id:int}")]
public async Task<ActionResult<UserViewDto>> GetById(int id)
{
    var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return u is null
        ? NotFound()
        : new UserViewDto(u.Id, u.Username, u.Role, u.IsActive);
}

[Authorize(Roles = "Admin,admin")]
[HttpGet]
public async Task<ActionResult<IEnumerable<UserViewDto>>> GetAll()
{
    var users = await _db.Users.AsNoTracking()
        .OrderBy(u => u.Username)
        .Select(u => new UserViewDto(u.Id, u.Username, u.Role, u.IsActive))
        .ToListAsync();
    return Ok(users);
}


}
