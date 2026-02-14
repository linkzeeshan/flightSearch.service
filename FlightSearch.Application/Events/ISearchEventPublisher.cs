namespace FlightSearch.Application.Events;

public interface ISearchEventPublisher
{
    Task PublishSearchStartedAsync(Guid searchSessionId, CancellationToken ct);

    Task PublishSupplierStartedAsync(Guid searchSessionId, string supplierCode, CancellationToken ct);

    Task PublishSupplierPartialAsync(Guid searchSessionId, string supplierCode, IReadOnlyList<FlightSearch.Contracts.Shared.OfferDto> offers, CancellationToken ct);

    Task PublishSupplierCompletedAsync(Guid searchSessionId, string supplierCode, int durationMs, CancellationToken ct);

    Task PublishSupplierFailedAsync(Guid searchSessionId, string supplierCode, FlightSearch.Contracts.Enums.SupplierErrorCodeDto errorCode, string message, int durationMs, bool isRetryable, CancellationToken ct);

    Task PublishSearchSnapshotAsync(Guid searchSessionId, IReadOnlyList<FlightSearch.Contracts.Shared.OfferDto> offers, int completedSuppliers, int failedSuppliers, CancellationToken ct);

    Task PublishSearchCompletedAsync(Guid searchSessionId, FlightSearch.Contracts.Enums.SearchStatusDto finalStatus, int totalOffers, IReadOnlyList<string> timedOutSuppliers, IReadOnlyList<string> failedSuppliers, CancellationToken ct);
}
