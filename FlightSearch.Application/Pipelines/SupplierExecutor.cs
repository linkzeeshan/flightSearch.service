using FlightSearch.Application.Execution;
using FlightSearch.Application.Abstractions;
using FlightSearch.Domain.Enums;

namespace FlightSearch.Application.Pipelines;

public sealed class SupplierExecutor
{
    private readonly SearchExecutionPolicy _policy;

    public SupplierExecutor(SearchExecutionPolicy policy)
    {
        _policy = policy;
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
