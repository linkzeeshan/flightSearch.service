using FlightSearch.Application.Abstractions;

namespace FlightSearch.Application.Pipelines;

public sealed class SnapshotDebouncer
{
    private readonly IStreamHub _streamHub;
    private readonly TimeSpan _debounce;
    private DateTime _lastSentUtc = DateTime.MinValue;

    public SnapshotDebouncer(IStreamHub streamHub, TimeSpan debounce)
    {
        _streamHub = streamHub;
        _debounce = debounce;
    }

    public async Task TryPublishAsync(Guid searchSessionId, object snapshotEvent, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        if (now - _lastSentUtc < _debounce)
            return;

        _lastSentUtc = now;
        await _streamHub.PublishAsync(searchSessionId, snapshotEvent, ct);
    }
}
