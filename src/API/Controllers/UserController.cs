using API.Models;
using BCrypt.Net;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    [HttpPost] // POST /api/users
    public async Task<ActionResult<UserViewDto>> Create(CreateUserDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
            return Conflict("Username already exists");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = user.Id },
            new UserViewDto(user.Id, user.Username, user.Role, user.IsActive));
    }

    [HttpGet("{id:int}")] // GET /api/users/1
    public async Task<ActionResult<UserViewDto>> GetById(int id)
    {
        var u = await _db.Users.FindAsync(id);
        return u is null
            ? NotFound()
            : new UserViewDto(u.Id, u.Username, u.Role, u.IsActive);
    }

    [HttpPatch("{id:int}/disable")] // PATCH /api/users/{id}/disable
    public async Task<IActionResult> Disable(int id)
    {
        var u = await _db.Users.FindAsync(id);
        if (u is null) return NotFound();
        u.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}