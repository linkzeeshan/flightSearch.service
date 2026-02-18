using System.Text.Json;
using FlightSearch.Application.Abstractions;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;
using StackExchange.Redis;

namespace FlightSearch.Infrastructure.Persistence;

/// <summary>
/// Redis-based search session store using:
/// - search:fp:{fingerprint} -> sessionId mapping
/// - search:meta:{sessionId} -> session metadata (JSON)
/// - search:offers:{sessionId} -> sorted set of offers (score = price)
/// </summary>
public sealed class RedisSearchSessionStore : ISearchSessionStore
{
    private readonly IConnectionMultiplexer _redis;
    private const int SessionTtlSeconds = 1800; // 30 minutes

    public RedisSearchSessionStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task CreateAsync(SearchSession session, CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var metaKey = $"search:meta:{session.Id}";

        var json = JsonSerializer.Serialize(new
        {
            session.Id,
            session.Fingerprint,
            session.Status,
            session.CreatedAtUtc,
            session.CompletedAtUtc
        });

        await db.StringSetAsync(metaKey, json, TimeSpan.FromSeconds(SessionTtlSeconds));
    }

    public async Task<SearchSession?> GetByIdAsync(Guid sessionId, CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var metaKey = $"search:meta:{sessionId}";

        var json = await db.StringGetAsync(metaKey);
        if (json.IsNullOrEmpty)
            return null;

        var data = JsonSerializer.Deserialize<SearchSessionData>(json.ToString());
        if (data == null)
            return null;

        return SearchSession.Create(data.Id, data.Fingerprint, data.CreatedAtUtc);
    }

    public async Task<SearchSession?> GetByFingerprintAsync(string fingerprint, CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var fpKey = $"search:fp:{fingerprint}";

        var sessionIdStr = await db.StringGetAsync(fpKey);
        if (sessionIdStr.IsNullOrEmpty)
            return null;

        if (!Guid.TryParse(sessionIdStr.ToString(), out var sessionId))
            return null;

        return await GetByIdAsync(sessionId, ct);
    }

    public async Task SetFingerprintMappingAsync(
        string fingerprint,
        Guid sessionId,
        TimeSpan ttl,
        CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var fpKey = $"search:fp:{fingerprint}";

        await db.StringSetAsync(fpKey, sessionId.ToString(), ttl);
    }

    public async Task UpdateStatusAsync(
        Guid sessionId,
        SearchStatus status,
        DateTime? completedAtUtc,
        CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var metaKey = $"search:meta:{sessionId}";

        var json = await db.StringGetAsync(metaKey);
        if (json.IsNullOrEmpty)
            return;

        var data = JsonSerializer.Deserialize<SearchSessionData>(json.ToString());
        if (data == null)
            return;

        data.Status = status;
        if (completedAtUtc.HasValue)
            data.CompletedAtUtc = completedAtUtc.Value;

        var updatedJson = JsonSerializer.Serialize(data);
        await db.StringSetAsync(metaKey, updatedJson, TimeSpan.FromSeconds(SessionTtlSeconds));
    }

    public async Task AddOffersAsync(
        Guid sessionId,
        IReadOnlyList<Offer> offers,
        CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var offersKey = $"search:offers:{sessionId}";

        // Use sorted set with price as score
        var entries = offers.Select(o => new SortedSetEntry(
            JsonSerializer.Serialize(o),
            (double)o.TotalPrice.Amount
        )).ToArray();

        await db.SortedSetAddAsync(offersKey, entries);
        await db.KeyExpireAsync(offersKey, TimeSpan.FromSeconds(SessionTtlSeconds));
    }

    public async Task<IReadOnlyList<Offer>> GetOffersAsync(
        Guid sessionId,
        CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var offersKey = $"search:offers:{sessionId}";

        // Get all offers
        var entries = await db.SortedSetRangeByRankAsync(offersKey, 0, -1);

        var offers = new List<Offer>();
        foreach (var entry in entries)
        {
            if (!entry.IsNullOrEmpty)
            {
                var offer = JsonSerializer.Deserialize<Offer>(entry.ToString());
                if (offer != null)
                    offers.Add(offer);
            }
        }

        return offers;
    }

    public async Task<IReadOnlyList<Offer>> GetTopOffersAsync(
        Guid sessionId,
        int count,
        CancellationToken ct)
    {
        var db = _redis.GetDatabase();
        var offersKey = $"search:offers:{sessionId}";

        // Get top N offers by price (ascending)
        var entries = await db.SortedSetRangeByRankAsync(offersKey, 0, count - 1);

        var offers = new List<Offer>();
        foreach (var entry in entries)
        {
            if (!entry.IsNullOrEmpty)
            {
                var offer = JsonSerializer.Deserialize<Offer>(entry.ToString());
                if (offer != null)
                    offers.Add(offer);
            }
        }

        return offers;
    }

    private class SearchSessionData
    {
        public Guid Id { get; set; }
        public string Fingerprint { get; set; } = string.Empty;
        public SearchStatus Status { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
    }
}
