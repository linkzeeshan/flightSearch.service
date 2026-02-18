using FlightSearch.Application.Execution;
using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Events;
using FlightSearch.Domain.Enums;

namespace FlightSearch.Application.Pipelines;

public sealed class SupplierExecutor
{
    private readonly SearchExecutionPolicy _policy;
    private readonly ISearchEventPublisher _eventPublisher;

    public SupplierExecutor(SearchExecutionPolicy policy, ISearchEventPublisher eventPublisher)
    {
        _policy = policy;
        _eventPublisher = eventPublisher;
    }

    public async Task<SupplierExecutionResult> ExecuteAsync(
        IAirlineSearchProvider provider,
        SearchExecutionContext context,
        CancellationToken ct)
    {
        var started = DateTime.UtcNow;

        try
        {
            using var supplierCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            supplierCts.CancelAfter(_policy.SupplierTimeout);

            // ✅ EXPLICIT SupplierStarted event BEFORE execution
            await _eventPublisher.PublishSupplierStartedAsync(
                context.SearchSessionId,
                provider.SupplierCode,
                ct);

            var offers = await provider.SearchAsync(context, supplierCts.Token);

            return new SupplierExecutionResult
            {
                SupplierCode = provider.SupplierCode,
                Status = SupplierStatus.Completed,
                DurationMs = (int)(DateTime.UtcNow - started).TotalMilliseconds,
                Offers = offers?.ToList() ?? new List<Domain.Entities.Offer>()
            };
        }
        catch (OperationCanceledException)
        {
            return new SupplierExecutionResult
            {
                SupplierCode = provider.SupplierCode,
                Status = SupplierStatus.TimedOut,
                DurationMs = (int)(DateTime.UtcNow - started).TotalMilliseconds,
                ErrorCode = "Timeout",
                ErrorMessage = "Supplier timeout"
            };
        }
        catch (Exception ex)
        {
            return new SupplierExecutionResult
            {
                SupplierCode = provider.SupplierCode,
                Status = SupplierStatus.Failed,
                DurationMs = (int)(DateTime.UtcNow - started).TotalMilliseconds,
                ErrorCode = "SupplierError",
                ErrorMessage = ex.Message
            };
        }
    }
}
