using FlightSearch.Application.Abstractions;
using FlightSearch.Contracts.Enums;
using FlightSearch.Contracts.Events;

namespace FlightSearch.Application.Events;

public sealed class SearchEventPublisher : ISearchEventPublisher
{
    private readonly IEventStream _eventStream;

    public SearchEventPublisher(IEventStream eventStream)
    {
        _eventStream = eventStream;
    }

    private static SearchEventDto Envelope(string eventType, Guid searchSessionId, object payload)
    {
        return new SearchEventDto
        {
            EventType = eventType,
            SearchSessionId = searchSessionId,
            TimestampUtc = DateTime.UtcNow,
            Payload = payload
        };
    }

    public Task PublishSearchStartedAsync(Guid searchSessionId, CancellationToken ct)
    {
        var payload = new { SearchSessionId = searchSessionId };
        return _eventStream.PublishAsync(searchSessionId, Envelope("search.started", searchSessionId, payload), ct);
    }

    public Task PublishSupplierStartedAsync(Guid searchSessionId, string supplierCode, CancellationToken ct)
    {
        var payload = new SupplierStartedEventDto
        {
            SupplierCode = supplierCode,
            StartedAtUtc = DateTime.UtcNow,
            Status = SupplierStatusDto.Running
        };

        return _eventStream.PublishAsync(searchSessionId, Envelope("supplier.started", searchSessionId, payload), ct);
    }

    public Task PublishSupplierPartialAsync(Guid searchSessionId, string supplierCode, IReadOnlyList<FlightSearch.Contracts.Shared.OfferDto> offers, CancellationToken ct)
    {
        var payload = new SupplierPartialResultEventDto
        {
            SupplierCode = supplierCode,
            Offers = offers.ToList()
        };

        return _eventStream.PublishAsync(searchSessionId, Envelope("supplier.partial", searchSessionId, payload), ct);
    }

    public Task PublishSupplierCompletedAsync(Guid searchSessionId, string supplierCode, int durationMs, CancellationToken ct)
    {
        var payload = new SupplierCompletedEventDto
        {
            SupplierCode = supplierCode,
            DurationMs = durationMs,
            CompletedAtUtc = DateTime.UtcNow,
            Status = SupplierStatusDto.Completed
        };

        return _eventStream.PublishAsync(searchSessionId, Envelope("supplier.completed", searchSessionId, payload), ct);
    }

    public Task PublishSupplierFailedAsync(Guid searchSessionId, string supplierCode, SupplierErrorCodeDto errorCode, string message, int durationMs, bool isRetryable, CancellationToken ct)
    {
        var payload = new SupplierFailedEventDto
        {
            SupplierCode = supplierCode,
            ErrorCode = errorCode,
            Message = message,
            DurationMs = durationMs,
            IsRetryable = isRetryable,
            OccurredAtUtc = DateTime.UtcNow
        };

        return _eventStream.PublishAsync(searchSessionId, Envelope("supplier.failed", searchSessionId, payload), ct);
    }

    public Task PublishSearchSnapshotAsync(Guid searchSessionId, IReadOnlyList<FlightSearch.Contracts.Shared.OfferDto> offers, int completedSuppliers, int failedSuppliers, CancellationToken ct)
    {
        var payload = new SearchSnapshotEventDto
        {
            Offers = offers.ToList(),
            TotalOffers = offers.Count,
            CompletedSuppliers = completedSuppliers,
            FailedSuppliers = failedSuppliers
        };

        return _eventStream.PublishAsync(searchSessionId, Envelope("search.snapshot", searchSessionId, payload), ct);
    }

    public Task PublishSearchCompletedAsync(Guid searchSessionId, SearchStatusDto finalStatus, int totalOffers, IReadOnlyList<string> timedOutSuppliers, IReadOnlyList<string> failedSuppliers, CancellationToken ct)
    {
        var payload = new SearchCompletedEventDto
        {
            FinalStatus = finalStatus,
            TotalOffers = totalOffers,
            TimedOutSuppliers = timedOutSuppliers.ToList(),
            FailedSuppliers = failedSuppliers.ToList()
        };

        return _eventStream.PublishAsync(searchSessionId, Envelope("search.completed", searchSessionId, payload), ct);
    }
}
