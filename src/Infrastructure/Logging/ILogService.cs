namespace Infrastructure.Logging;

public interface ILogService
{
    Task LogAsync(string level, string message, CancellationToken ct = default);
}