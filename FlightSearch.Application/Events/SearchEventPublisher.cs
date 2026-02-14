using FlightSearch.Application.Abstractions;
using FlightSearch.Contracts.Enums;
using FlightSearch.Contracts.Events;

namespace FlightSearch.Application.Events;
//typed SSE payloads
public sealed class SearchEventPublisher : ISearchEventPublisher
{
    private readonly IStreamHub _streamHub;

    public SearchEventPublisher(IStreamHub streamHub)
    {
        _streamHub = streamHub;
    }

    private static SearchEventDto Envelope(Guid searchSessionId, string type, object payload)
    {
        return new SearchEventDto
        {
            Type = type,
            SearchSessionId = searchSessionId,
            TimestampUtc = DateTime.UtcNow,
            Payload = payload
        };
    }

    public Task PublishSearchStartedAsync(Guid searchSessionId, CancellationToken ct)
    {
        var payload = new { SearchSessionId = searchSessionId };
        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SearchStarted, payload), ct);
    }

    public Task PublishSupplierStartedAsync(Guid searchSessionId, string supplierCode, CancellationToken ct)
    {
        var payload = new SupplierStartedEventDto
        {
            SupplierCode = supplierCode,
            StartedAtUtc = DateTime.UtcNow,
            Status = SupplierStatusDto.Running
        };

        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SupplierStarted, payload), ct);
    }

    public Task PublishSupplierPartialAsync(Guid searchSessionId, string supplierCode, IReadOnlyList<FlightSearch.Contracts.Shared.OfferDto> offers, CancellationToken ct)
    {
        var payload = new SupplierPartialResultEventDto
        {
            SupplierCode = supplierCode,
            Offers = offers.ToList()
        };

        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SupplierPartialResult, payload), ct);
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

        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SupplierCompleted, payload), ct);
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

        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SupplierFailed, payload), ct);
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

        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SearchSnapshot, payload), ct);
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

        return _streamHub.PublishAsync(searchSessionId, Envelope(searchSessionId, SearchEventTypes.SearchCompleted, payload), ct);
    }
}
