namespace API.Services;

public interface ILogService
{
    Task LogAsync(string level, string message, int? relatedUserId = null, int? relatedIncidentId = null);
    Task<IReadOnlyList<string>> GetRecentRawAsync(int count = 100);
}