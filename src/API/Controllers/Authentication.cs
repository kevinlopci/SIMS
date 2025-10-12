// src/API/Controllers/AuthController.cs
using API.Models;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuthController(AppDbContext db) => _db = db;

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var u = await _db.Users.SingleOrDefaultAsync(x => x.Username == dto.Username);
        if (u is null) return Unauthorized();
        var ok = BCrypt.Net.BCrypt.Verify(dto.Password, u.PasswordHash);
        if (!ok || !u.IsActive) return Unauthorized();
        return Ok(new { username = u.Username, role = u.Role, active = u.IsActive });
    }
}