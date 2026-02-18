using FlightSearch.Application.Abstractions;
using FlightSearch.Domain.ValueObjects;
using StackExchange.Redis;

namespace FlightSearch.Infrastructure.Locks;

public sealed class RedisExecutionLock : IExecutionLock
{
    private readonly IConnectionMultiplexer _redis;
    private readonly string _lockToken;

    public RedisExecutionLock(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _lockToken = Guid.NewGuid().ToString("N");
    }

    public async Task<bool> TryAcquireAsync(
        RequestFingerprint fingerprint,
        TimeSpan ttl,
        CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var key = $"lock:search:{fingerprint.Value}";

        // SET key token NX PX ttl
        var acquired = await db.StringSetAsync(
            key,
            _lockToken,
            ttl,
            When.NotExists,
            CommandFlags.None);

        return acquired;
    }

    public async Task ReleaseAsync(RequestFingerprint fingerprint, CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var key = $"lock:search:{fingerprint.Value}";

        // Lua script to ensure we only delete our own lock
        var script = @"
            if redis.call('get', KEYS[1]) == ARGV[1] then
                return redis.call('del', KEYS[1])
            else
                return 0
            end";

        await db.ScriptEvaluateAsync(
            script,
            new RedisKey[] { key },
            new RedisValue[] { _lockToken });
    }
}
