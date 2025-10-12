using API.Models;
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
    public UsersController(AppDbContext db) => _db = db;

    //  Only Admin can create users
[Authorize(Roles = "Admin,admin")]    [HttpPost]
    public async Task<ActionResult<UserViewDto>> Create(CreateUserDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
            return Conflict("Username already exists");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role, // default if none
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = user.Id },
            new UserViewDto(user.Id, user.Username, user.Role, user.IsActive));
    }

    //  Only authenticated users (or admin) can view
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserViewDto>> GetById(int id)
    {
        var u = await _db.Users.FindAsync(id);
        return u is null
            ? NotFound()
            : new UserViewDto(u.Id, u.Username, u.Role, u.IsActive);
    }

    //  Admin-only list of all users
[Authorize(Roles = "Admin,admin")]    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserViewDto>>> GetAll()
    {
        var users = await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(u => new UserViewDto(u.Id, u.Username, u.Role, u.IsActive))
            .ToListAsync();

        return Ok(users);
    }

    // Admin-only disable
[Authorize(Roles = "Admin,admin")]    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id)
    {
        var u = await _db.Users.FindAsync(id);
        if (u is null) return NotFound();

        u.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
