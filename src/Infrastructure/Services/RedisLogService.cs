using System.Text.Json;
using Infrastructure.Logging;
using StackExchange.Redis;

namespace API.Services;

public class RedisLogService : ILogService
{
    private readonly IConnectionMultiplexer _mux;
    private const string Key = "sims:logs";

    public RedisLogService(IConnectionMultiplexer mux) => _mux = mux;

    public async Task LogAsync(string level, string message, CancellationToken ct = default)
    {
        var db = _mux.GetDatabase();
        var entry = new LogEntry(Guid.NewGuid(), DateTimeOffset.UtcNow, level, message);
        await db.ListLeftPushAsync(Key, JsonSerializer.Serialize(entry));
        await db.ListTrimAsync(Key, 0, 9999);
    }
}