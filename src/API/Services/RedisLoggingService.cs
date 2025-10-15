using StackExchange.Redis;

namespace API.Services;

public class RedisLogService : ILogService
{
    private const string Key = "sims:logs";
    private readonly IDatabase _db;
    private readonly IConnectionMultiplexer _mux;
    private readonly object _idLock = new();
    private int _idCache;

    public RedisLogService(IConnectionMultiplexer mux)
    {
        _mux = mux;
        _db = mux.GetDatabase();
        _idCache = 0;
    }

    public async Task LogAsync(string level, string message, int? relatedUserId = null, int? relatedIncidentId = null)
    {
        // cheap in-proc id (good enough for demo); swap to INCR if you want global monotonic ids:
        // var id = (int)await _db.StringIncrementAsync("sims:logs:id");
        int id;
        lock (_idLock) { _idCache++; id = _idCache; }

        var entry = new LogEntry(
            Id: id,
            Timestamp: DateTime.UtcNow,
            Level: level,
            Message: message,
            RelatedUserId: relatedUserId,
            RelatedIncidentId: relatedIncidentId
        );

        await _db.ListLeftPushAsync(Key, entry.ToJson());
        // optional trim to cap list size:
        await _db.ListTrimAsync(Key, 0, 9999); // keep last 10k
    }

    public async Task<IReadOnlyList<string>> GetRecentRawAsync(int count = 100)
    {
        var vals = await _db.ListRangeAsync(Key, 0, count - 1);
        return vals.Select(v => (string)v!).ToList();
    }
}