using System.Collections.Concurrent;
using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Execution;
using FlightSearch.Application.Pipelines;

namespace FlightSearch.Application.Suppliers.Coordination;

public sealed class SupplierExecutionCoordinator
{
    private readonly SupplierExecutor _executor;
    private readonly SearchExecutionPolicy _policy;

    public SupplierExecutionCoordinator(SupplierExecutor executor, SearchExecutionPolicy policy)
    {
        _executor = executor;
        _policy = policy;
    }

    public async Task<IReadOnlyList<SupplierExecutionResult>> ExecuteAllAsync(
        IEnumerable<IAirlineSearchProvider> providers,
        SearchExecutionContext context,
        CancellationToken ct)
    {
        var results = new ConcurrentBag<SupplierExecutionResult>();
        using var semaphore = new SemaphoreSlim(_policy.MaxParallelSuppliers);

        var tasks = providers.Select(async p =>
        {
            await semaphore.WaitAsync(ct);
            try
            {
                var r = await _executor.ExecuteAsync(p, context, ct);
                results.Add(r);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
        return results.ToList();
    }
}
