using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Dedupe;
using FlightSearch.Application.Events;
using FlightSearch.Application.Execution;
using FlightSearch.Application.Features.Search;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Orchestration;

public sealed class SearchOrchestrator : ISearchOrchestrator
{
    private readonly ISearchSessionStore _store;
    private readonly IExecutionLock _executionLock;
    private readonly IStreamHub _streamHub;
    private readonly IOfferDeduplicator _deduplicator;
    private readonly SearchExecutionRegistry _registry;
    private readonly SearchExecutionPolicy _policy;
    private readonly IEnumerable<IAirlineSearchProvider> _providers;
    private readonly IIdGenerator _idGenerator;
    private readonly IClock _clock;

    private readonly FlightSearch.Application.Suppliers.Coordination.SupplierExecutionCoordinator _coordinator;
    private readonly FlightSearch.Application.Pipelines.SnapshotDebouncer _snapshotDebouncer;

    private readonly Mapping.DomainToContractMapper _mapper;
    private readonly Events.ISearchEventPublisher _eventPublisher;

    public SearchOrchestrator(
        ISearchSessionStore store,
        IExecutionLock executionLock,
        IStreamHub streamHub,
        IOfferDeduplicator deduplicator,
        SearchExecutionRegistry registry,
        SearchExecutionPolicy policy,
        IEnumerable<IAirlineSearchProvider> providers,
        IIdGenerator idGenerator,
        IClock clock,
        FlightSearch.Application.Suppliers.Coordination.SupplierExecutionCoordinator coordinator,
        FlightSearch.Application.Pipelines.SnapshotDebouncer snapshotDebouncer,
        Mapping.DomainToContractMapper mapper,
        Events.ISearchEventPublisher eventPublisher)
    {
        _store = store;
        _executionLock = executionLock;
        _streamHub = streamHub;
        _deduplicator = deduplicator;
        _registry = registry;
        _policy = policy;
        _providers = providers;
        _idGenerator = idGenerator;
        _clock = clock;
        _coordinator = coordinator;
        _snapshotDebouncer = snapshotDebouncer;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<StartSearchResult> StartAsync(StartSearchCommand command, CancellationToken ct)
    {
        var fingerprint = new RequestFingerprint
        {
            Value = BuildFingerprint(command)
        };

        // Try attach in-memory first
        if (_registry.TryAttach(fingerprint, out var existingContext))
        {
            return new StartSearchResult
            {
                SearchSessionId = existingContext!.SearchSessionId,
                JoinedExisting = true,
                Status = SearchStatus.Running
            };
        }

        var sessionId = _idGenerator.NewGuid();

        // Distributed lock (cross-instance protection)
        var lockAcquired = await _executionLock.TryAcquireAsync(
            fingerprint,
            _policy.ExecutionLockTtl,
            ct);

        if (!lockAcquired)
        {
            return new StartSearchResult
            {
                SearchSessionId = sessionId,
                JoinedExisting = true,
                Status = SearchStatus.Running
            };
        }

        var session = new SearchSession
        {
            Id = sessionId,
            Fingerprint = fingerprint,
            Status = SearchStatus.Running,
            CreatedAtUtc = _clock.UtcNow
        };

        await _store.CreateAsync(session, ct);

        var context = _registry.CreateNew(sessionId, fingerprint);

        _ = Task.Run(() => ExecuteSearchAsync(context, command), CancellationToken.None);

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

    private async Task ExecuteSearchAsync(SearchExecutionContext context, StartSearchCommand command)
    {
        var timedOutSuppliers = new List<string>();
        var failedSuppliers = new List<string>();
        var totalOffers = 0;

        try
        {
            using var globalCts = CancellationTokenSource.CreateLinkedTokenSource(context.LifetimeCts.Token);
            globalCts.CancelAfter(_policy.GlobalTimeout);

            // 1) Search started (typed event)
            await _eventPublisher.PublishSearchStartedAsync(context.SearchSessionId, CancellationToken.None);

            // 2) Execute suppliers with global timeout
            var results = await _coordinator.ExecuteAllAsync(_providers, context, globalCts.Token);

            foreach (var r in results)
            {
                // Track supplier outcome (for final completion event)
                if (r.Status == SupplierStatus.TimedOut)
                    timedOutSuppliers.Add(r.SupplierCode);

                if (r.Status == SupplierStatus.Failed)
                    failedSuppliers.Add(r.SupplierCode);

                // Publish supplier completed/failed events (typed)
                if (r.Status == SupplierStatus.Completed)
                {
                    await _eventPublisher.PublishSupplierCompletedAsync(
                        context.SearchSessionId,
                        r.SupplierCode,
                        r.DurationMs,
                        CancellationToken.None);
                }
                else if (r.Status == SupplierStatus.TimedOut)
                {
                    await _eventPublisher.PublishSupplierFailedAsync(
                        context.SearchSessionId,
                        r.SupplierCode,
                        FlightSearch.Contracts.Enums.SupplierErrorCodeDto.Timeout,
                        "Supplier timeout",
                        r.DurationMs,
                        isRetryable: false,
                        CancellationToken.None);
                }
                else if (r.Status == SupplierStatus.Failed)
                {
                    await _eventPublisher.PublishSupplierFailedAsync(
                        context.SearchSessionId,
                        r.SupplierCode,
                        FlightSearch.Contracts.Enums.SupplierErrorCodeDto.SupplierError,
                        r.ErrorMessage ?? "Supplier failed",
                        r.DurationMs,
                        isRetryable: true,
                        CancellationToken.None);
                }

                // Offers processing
                if (r.Offers.Count > 0)
                {
                    var newOffers = _deduplicator.FilterNew(context.SearchSessionId, r.Offers);

                    if (newOffers.Count > 0)
                    {
                        await _store.AddOffersAsync(context.SearchSessionId, newOffers, CancellationToken.None);

                        totalOffers += newOffers.Count;

                        // Map Domain -> Contracts
                        var dtoOffers = newOffers.Select(_mapper.MapOffer).ToList();

                        // Supplier partial result (typed)
                        await _eventPublisher.PublishSupplierPartialAsync(
                            context.SearchSessionId,
                            r.SupplierCode,
                            dtoOffers,
                            CancellationToken.None);

                        // Snapshot (debounced)
                        if (_snapshotDebouncer.ShouldPublish())
                        {
                            var completedCount = results.Count(x => x.Status == SupplierStatus.Completed);
                            var failedCount = results.Count(x => x.Status == SupplierStatus.Failed || x.Status == SupplierStatus.TimedOut);

                            await _eventPublisher.PublishSearchSnapshotAsync(
                                context.SearchSessionId,
                                dtoOffers, // for now send latest batch; later you can send merged list from Redis
                                completedCount,
                                failedCount,
                                CancellationToken.None);
                        }
                    }
                }
            }

            // 3) Update status + final event
            context.IsCompleted = true;
            context.CompletedAtUtc = _clock.UtcNow;

            await _store.UpdateStatusAsync(context.SearchSessionId, SearchStatus.Completed, context.CompletedAtUtc, CancellationToken.None);

            await _eventPublisher.PublishSearchCompletedAsync(
                context.SearchSessionId,
                FlightSearch.Contracts.Enums.SearchStatusDto.Completed,
                totalOffers,
                timedOutSuppliers,
                failedSuppliers,
                CancellationToken.None);

            // Release distributed lock if you hold it (do this where you acquired it)
            // await _executionLock.ReleaseAsync(context.Fingerprint, CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            // Global timeout reached
            await _store.UpdateStatusAsync(context.SearchSessionId, SearchStatus.Timeout, _clock.UtcNow, CancellationToken.None);

            await _eventPublisher.PublishSearchCompletedAsync(
                context.SearchSessionId,
                FlightSearch.Contracts.Enums.SearchStatusDto.Timeout,
                totalOffers,
                timedOutSuppliers,
                failedSuppliers,
                CancellationToken.None);
        }
        catch
        {
            await _store.UpdateStatusAsync(context.SearchSessionId, SearchStatus.Failed, _clock.UtcNow, CancellationToken.None);

            await _eventPublisher.PublishSearchCompletedAsync(
                context.SearchSessionId,
                FlightSearch.Contracts.Enums.SearchStatusDto.Failed,
                totalOffers,
                timedOutSuppliers,
                failedSuppliers,
                CancellationToken.None);
        }
    }



    private async Task ExecuteSupplierAsync(
        IAirlineSearchProvider supplier,
        SearchExecutionContext context)
    {
        try
        {
            var offers = await supplier.SearchAsync(context, context.LifetimeCts.Token);

            var newOffers = _deduplicator.FilterNew(
                context.SearchSessionId,
                offers);

            foreach (var offer in newOffers)
                context.OfferBuffer.Add(offer);

            await _store.AddOffersAsync(
                context.SearchSessionId,
                newOffers,
                CancellationToken.None);
        }
        catch
        {
            // handled later
        }
    }

    private string BuildFingerprint(StartSearchCommand command)
    {
        return $"{command.TripType}-{command.Currency}-{string.Join(",", command.Suppliers)}";
    }
}
