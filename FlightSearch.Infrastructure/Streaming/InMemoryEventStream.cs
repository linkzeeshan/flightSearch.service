using System.Collections.Concurrent;
using System.Threading.Channels;
using FlightSearch.Application.Abstractions;
using FlightSearch.Contracts.Events;

namespace FlightSearch.Infrastructure.Streaming;

public sealed class InMemoryEventStream : IEventStream
{
    private readonly ConcurrentDictionary<Guid, Channel<SearchEventDto>> _channels = new();

    public async Task PublishAsync(Guid searchSessionId, SearchEventDto evt, CancellationToken ct)
    {
        if (_channels.TryGetValue(searchSessionId, out var channel))
        {
            await channel.Writer.WriteAsync(evt, ct);
        }
    }

    public async IAsyncEnumerable<SearchEventDto> SubscribeAsync(
        Guid searchSessionId,
        CancellationToken ct)
    {
        var channel = _channels.GetOrAdd(searchSessionId, _ =>
            Channel.CreateUnbounded<SearchEventDto>(new UnboundedChannelOptions
            {
                SingleReader = false,
                SingleWriter = false
            }));

        await foreach (var evt in channel.Reader.ReadAllAsync(ct))
        {
            yield return evt;
        }
    }

    public void CompleteStream(Guid searchSessionId)
    {
        if (_channels.TryRemove(searchSessionId, out var channel))
        {
            channel.Writer.Complete();
        }
    }
}
