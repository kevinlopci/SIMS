namespace Infrastructure.Logging;

public record LogEntry(Guid Id, DateTimeOffset Timestamp, string Level, string Message);