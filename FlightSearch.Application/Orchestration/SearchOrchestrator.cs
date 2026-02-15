using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Dedupe;
using FlightSearch.Application.Events;
using FlightSearch.Application.Execution;
using FlightSearch.Application.Features.Search;
using FlightSearch.Application.Fingerprinting;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Orchestration;

public sealed class SearchOrchestrator : ISearchOrchestrator
{
    private readonly ISearchSessionStore _store;
    private readonly IExecutionLock _executionLock;
    private readonly IOfferDeduplicator _deduplicator;
    private readonly SearchExecutionRegistry _registry;
    private readonly SearchExecutionPolicy _policy;
    private readonly IEnumerable<IAirlineSearchProvider> _providers;
    private readonly IIdGenerator _idGenerator;
    private readonly IClock _clock;
    private readonly FingerprintBuilder _fingerprintBuilder;
    private readonly Suppliers.Coordination.SupplierExecutionCoordinator _coordinator;
    private readonly Pipelines.SnapshotDebouncer _snapshotDebouncer;
    private readonly Mapping.DomainToContractMapper _mapper;
    private readonly ISearchEventPublisher _eventPublisher;

    public SearchOrchestrator(
        ISearchSessionStore store,
        IExecutionLock executionLock,
        IOfferDeduplicator deduplicator,
        SearchExecutionRegistry registry,
        SearchExecutionPolicy policy,
        IEnumerable<IAirlineSearchProvider> providers,
        IIdGenerator idGenerator,
        IClock clock,
        FingerprintBuilder fingerprintBuilder,
        Suppliers.Coordination.SupplierExecutionCoordinator coordinator,
        Pipelines.SnapshotDebouncer snapshotDebouncer,
        Mapping.DomainToContractMapper mapper,
        ISearchEventPublisher eventPublisher)
    {
        _store = store;
        _executionLock = executionLock;
        _deduplicator = deduplicator;
        _registry = registry;
        _policy = policy;
        _providers = providers;
        _idGenerator = idGenerator;
        _clock = clock;
        _fingerprintBuilder = fingerprintBuilder;
        _coordinator = coordinator;
        _snapshotDebouncer = snapshotDebouncer;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<StartSearchResult> StartAsync(StartSearchCommand command, CancellationToken ct)
    {
        // Build deterministic fingerprint
        var fingerprint = _fingerprintBuilder.Build(command);

        // Try attach to in-memory running search first (same instance)
        if (_registry.TryAttach(fingerprint, out var existingContext))
        {
            return new StartSearchResult
            {
                SearchSessionId = existingContext!.SearchSessionId,
                JoinedExisting = true,
                Status = SearchStatus.Running
            };
        }

        // Distributed lock (cross-instance protection)
        var lockAcquired = await _executionLock.TryAcquireAsync(
            fingerprint,
            _policy.ExecutionLockTtl,
            ct);

        if (!lockAcquired)
        {
            // Another instance is running this search
            // Get the existing sessionId from fingerprint mapping
            var existingSession = await _store.GetByFingerprintAsync(fingerprint.Value, ct);
            
            if (existingSession != null)
            {
                return new StartSearchResult
                {
                    SearchSessionId = existingSession.Id,
                    JoinedExisting = true,
                    Status = existingSession.Status
                };
            }

            // Fallback: lock exists but no session found (race condition)
            // Return a new ID and let client retry or wait
            return new StartSearchResult
            {
                SearchSessionId = _idGenerator.NewGuid(),
                JoinedExisting = true,
                Status = SearchStatus.Running
            };
        }

        // We acquired the lock - create new search
        var sessionId = _idGenerator.NewGuid();
        var session = SearchSession.Create(sessionId, fingerprint.Value, _clock.UtcNow);

        await _store.CreateAsync(session, ct);
        
        // Store fingerprint -> sessionId mapping for cross-instance join
        await _store.SetFingerprintMappingAsync(fingerprint.Value, sessionId, _policy.ExecutionLockTtl, ct);

        var context = _registry.CreateNew(sessionId, fingerprint);
        context.Currency = command.Currency;

        // Fire and forget execution
        _ = Task.Run(() => ExecuteSearchAsync(context, command, fingerprint), CancellationToken.None);

        return new StartSearchResult
        {
            SearchSessionId = sessionId,
            JoinedExisting = false,
            Status = SearchStatus.Running
        };
    }

    public Task AttachClientAsync(Guid searchSessionId, string connectionId, CancellationToken ct)
    {
        if (_registry.TryGetBySessionId(searchSessionId, out var context))
        {
            context!.ConnectedClients.Add(connectionId);
        }

        return Task.CompletedTask;
    }

    private async Task ExecuteSearchAsync(SearchExecutionContext context, StartSearchCommand command, RequestFingerprint fingerprint)
    {
        var timedOutSuppliers = new List<string>();
        var failedSuppliers = new List<string>();
        var completedSuppliers = new List<string>();
        var totalOffers = 0;

        try
        {
            using var globalCts = CancellationTokenSource.CreateLinkedTokenSource(context.LifetimeCts.Token);
            globalCts.CancelAfter(_policy.GlobalTimeout);

            // 1) Search started event
            await _eventPublisher.PublishSearchStartedAsync(context.SearchSessionId, CancellationToken.None);

            // 2) TRUE STREAMING: Process each supplier result as it completes
            await foreach (var result in _coordinator.ExecuteAllStreamingAsync(_providers, context, globalCts.Token))
            {
                // Event 1: SupplierStarted (implicit - already running when we get result)
                // We could emit this before execution starts, but result arrival is sufficient

                // Track supplier outcome
                if (result.Status == SupplierStatus.Completed)
                    completedSuppliers.Add(result.SupplierCode);
                else if (result.Status == SupplierStatus.TimedOut)
                    timedOutSuppliers.Add(result.SupplierCode);
                else if (result.Status == SupplierStatus.Failed)
                    failedSuppliers.Add(result.SupplierCode);

                // Event 2: Process offers if any (SupplierPartialResult)
                if (result.Offers.Count > 0)
                {
                    var newOffers = _deduplicator.FilterNew(context.SearchSessionId, result.Offers);

                    if (newOffers.Count > 0)
                    {
                        await _store.AddOffersAsync(context.SearchSessionId, newOffers, CancellationToken.None);
                        totalOffers += newOffers.Count;

                        // Add to context buffer for merged snapshot
                        foreach (var offer in newOffers)
                            context.OfferBuffer.Add(offer);

                        // Map Domain -> Contracts
                        var dtoOffers = newOffers.Select(_mapper.MapOffer).ToList();

                        // Publish supplier partial result
                        await _eventPublisher.PublishSupplierPartialAsync(
                            context.SearchSessionId,
                            result.SupplierCode,
                            dtoOffers,
                            CancellationToken.None);
                    }
                }

                // Event 3: SupplierCompleted or SupplierFailed
                if (result.Status == SupplierStatus.Completed)
                {
                    await _eventPublisher.PublishSupplierCompletedAsync(
                        context.SearchSessionId,
                        result.SupplierCode,
                        result.DurationMs,
                        CancellationToken.None);
                }
                else if (result.Status == SupplierStatus.TimedOut)
                {
                    await _eventPublisher.PublishSupplierFailedAsync(
                        context.SearchSessionId,
                        result.SupplierCode,
                        Contracts.Enums.SupplierErrorCodeDto.Timeout,
                        "Supplier timeout",
                        result.DurationMs,
                        isRetryable: false,
                        CancellationToken.None);
                }
                else if (result.Status == SupplierStatus.Failed)
                {
                    await _eventPublisher.PublishSupplierFailedAsync(
                        context.SearchSessionId,
                        result.SupplierCode,
                        Contracts.Enums.SupplierErrorCodeDto.SupplierError,
                        result.ErrorMessage ?? "Supplier failed",
                        result.DurationMs,
                        isRetryable: true,
                        CancellationToken.None);
                }

                // Event 4: SearchSnapshot (debounced, merged view)
                var now = _clock.UtcNow;
                if (_snapshotDebouncer.ShouldPublish(context.SearchSessionId, now))
                {
                    // Get merged offers from buffer (top N by price)
                    var mergedOffers = context.OfferBuffer
                        .OrderBy(o => o.TotalPrice.Amount)
                        .Take(50) // Top 50 cheapest
                        .Select(_mapper.MapOffer)
                        .ToList();

                    await _eventPublisher.PublishSearchSnapshotAsync(
                        context.SearchSessionId,
                        mergedOffers,
                        completedSuppliers.Count,
                        failedSuppliers.Count + timedOutSuppliers.Count,
                        CancellationToken.None);
                }
            }

            // 3) Final event: SearchCompleted
            context.IsCompleted = true;
            context.CompletedAtUtc = _clock.UtcNow;

            await _store.UpdateStatusAsync(context.SearchSessionId, SearchStatus.Completed, context.CompletedAtUtc, CancellationToken.None);

            await _eventPublisher.PublishSearchCompletedAsync(
                context.SearchSessionId,
                Contracts.Enums.SearchStatusDto.Completed,
                totalOffers,
                timedOutSuppliers,
                failedSuppliers,
                CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            // Global timeout reached
            await _store.UpdateStatusAsync(context.SearchSessionId, SearchStatus.Timeout, _clock.UtcNow, CancellationToken.None);

            await _eventPublisher.PublishSearchCompletedAsync(
                context.SearchSessionId,
                Contracts.Enums.SearchStatusDto.Timeout,
                totalOffers,
                timedOutSuppliers,
                failedSuppliers,
                CancellationToken.None);
        }
        catch (Exception)
        {
            await _store.UpdateStatusAsync(context.SearchSessionId, SearchStatus.Failed, _clock.UtcNow, CancellationToken.None);

            await _eventPublisher.PublishSearchCompletedAsync(
                context.SearchSessionId,
                Contracts.Enums.SearchStatusDto.Failed,
                totalOffers,
                timedOutSuppliers,
                failedSuppliers,
                CancellationToken.None);
        }
        finally
        {
            // CRITICAL: Release distributed lock
            try
            {
                await _executionLock.ReleaseAsync(fingerprint, CancellationToken.None);
            }
            catch
            {
                // Log but don't throw - lock will expire anyway
            }

            // Cleanup registry
            _registry.Remove(fingerprint, context.SearchSessionId);
            
            // Cleanup debouncer
            _snapshotDebouncer.Cleanup(context.SearchSessionId);

            // Dispose CTS
            context.LifetimeCts.Dispose();
        }
    }



}
