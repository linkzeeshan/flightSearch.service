using FlightSearch.Contracts.Events;

namespace FlightSearch.Application.Abstractions;

public interface IEventStream
{
    IAsyncEnumerable<SearchEventDto> SubscribeAsync(
        Guid searchSessionId,
        CancellationToken ct);
    
    Task PublishAsync(Guid searchSessionId, SearchEventDto evt, CancellationToken ct);
}
