using System.Collections.Concurrent;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Execution;

public sealed class SearchExecutionRegistry
{
    private readonly ConcurrentDictionary<string, SearchExecutionContext> _byFingerprint = new();
    private readonly ConcurrentDictionary<Guid, SearchExecutionContext> _bySessionId = new();

    public bool TryAttach(RequestFingerprint fingerprint, out SearchExecutionContext? context)
        => _byFingerprint.TryGetValue(fingerprint.Value, out context);

    public bool TryGetBySessionId(Guid sessionId, out SearchExecutionContext? context)
        => _bySessionId.TryGetValue(sessionId, out context);

    public SearchExecutionContext CreateNew(Guid sessionId, RequestFingerprint fingerprint)
    {
        var ctx = new SearchExecutionContext
        {
            SearchSessionId = sessionId,
            Fingerprint = fingerprint,
            StartedAtUtc = DateTime.UtcNow
        };

        _byFingerprint[fingerprint.Value] = ctx;
        _bySessionId[sessionId] = ctx;

        return ctx;
    }

    public void Remove(RequestFingerprint fingerprint, Guid sessionId)
    {
        _byFingerprint.TryRemove(fingerprint.Value, out _);
        _bySessionId.TryRemove(sessionId, out _);
    }
}
