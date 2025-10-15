// src/API/Controllers/AuthController.cs
using API.Models;
using API.Services;
using Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _cfg;
    private readonly ILogService _log;

    public AuthController(AppDbContext db, IConfiguration cfg, ILogService log)
    {
        _db = db;
        _cfg = cfg;
        _log = log;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var u = await _db.Users.SingleOrDefaultAsync(x => x.Username == dto.Username);
        if (u is null)
        {
            await _log.LogAsync("Warning", $"Login failed: user '{dto.Username}' not found");
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var ok = BCrypt.Net.BCrypt.Verify(dto.Password, u.PasswordHash);
        if (!ok)
        {
            await _log.LogAsync("Warning", $"Login failed: wrong password for '{dto.Username}'");
            return Unauthorized(new { message = "Invalid credentials." });
        }

        if (!u.IsActive)
        {
            await _log.LogAsync("Warning", $"Login failed: inactive user '{dto.Username}'");
            return Unauthorized(new { message = "User is inactive." });
        }

        var token = CreateJwt(u, _cfg);
        await _log.LogAsync("Info", $"Login success for '{u.Username}'", relatedUserId: u.Id);
        return Ok(new { token, username = u.Username, role = u.Role });
    }

    private static string CreateJwt(User u, IConfiguration cfg)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.Username),
            new Claim(ClaimTypes.Role, u.Role),
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: cfg["Jwt:Issuer"],
            audience: cfg["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
