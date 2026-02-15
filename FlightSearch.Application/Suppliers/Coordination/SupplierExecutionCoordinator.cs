using System.Threading.Channels;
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

    /// <summary>
    /// Executes suppliers in parallel with concurrency limit and streams results as they complete.
    /// This is NOT an aggregator - results are yielded immediately via IAsyncEnumerable.
    /// </summary>
    public async IAsyncEnumerable<SupplierExecutionResult> ExecuteAllStreamingAsync(
        IEnumerable<IAirlineSearchProvider> providers,
        SearchExecutionContext context,
        CancellationToken ct)
    {
        var providerList = providers.ToList();
        if (providerList.Count == 0)
            yield break;

        var channel = Channel.CreateUnbounded<SupplierExecutionResult>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

        using var semaphore = new SemaphoreSlim(_policy.MaxParallelSuppliers);
        var producerTask = Task.Run(async () =>
        {
            var tasks = providerList.Select(async provider =>
            {
                await semaphore.WaitAsync(ct);
                try
                {
                    var result = await _executor.ExecuteAsync(provider, context, ct);
                    await channel.Writer.WriteAsync(result, ct);
                }
                catch (Exception ex)
                {
                    // If executor fails catastrophically, write a failed result
                    await channel.Writer.WriteAsync(new SupplierExecutionResult
                    {
                        SupplierCode = provider.SupplierCode,
                        Status = Domain.Enums.SupplierStatus.Failed,
                        ErrorMessage = ex.Message,
                        DurationMs = 0
                    }, CancellationToken.None);
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);
            channel.Writer.Complete();
        }, ct);

        // Stream results as they arrive
        await foreach (var result in channel.Reader.ReadAllAsync(ct))
        {
            yield return result;
        }

        await producerTask;
    }
}
