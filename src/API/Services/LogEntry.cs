using System.Text.Json;

namespace API.Services;

public record LogEntry(
    int Id,
    DateTime Timestamp,
    string Level,
    string Message,
    int? RelatedUserId,
    int? RelatedIncidentId
)
{
    public string ToJson() => JsonSerializer.Serialize(this);
    public static LogEntry FromJson(string s) => JsonSerializer.Deserialize<LogEntry>(s)!;
}

    