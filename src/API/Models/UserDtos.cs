namespace API.Models;

public record CreateUserDto(string Username, string Password, string Role);
public record LoginDto(string Username, string Password);
public record UserViewDto(int Id, string Username, string Role, bool IsActive);