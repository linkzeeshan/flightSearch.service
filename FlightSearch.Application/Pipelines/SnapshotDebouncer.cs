using FlightSearch.Application.Execution;
using System.Collections.Concurrent;

namespace FlightSearch.Application.Pipelines;

public sealed class SnapshotDebouncer
{
    private readonly SearchExecutionPolicy _policy;
    private readonly ConcurrentDictionary<Guid, DateTime> _lastPublished = new();

    public SnapshotDebouncer(SearchExecutionPolicy policy)
    {
        _policy = policy;
    }

    public bool ShouldPublish(Guid searchSessionId, DateTime now)
    {
        if (!_lastPublished.TryGetValue(searchSessionId, out var lastTime))
        {
            _lastPublished[searchSessionId] = now;
            return true;
        }

        var elapsed = now - lastTime;
        if (elapsed >= _policy.SnapshotDebounce)
        {
            _lastPublished[searchSessionId] = now;
            return true;
        }

        return false;
    }

    public void Cleanup(Guid searchSessionId)
    {
        _lastPublished.TryRemove(searchSessionId, out _);
    }
}
