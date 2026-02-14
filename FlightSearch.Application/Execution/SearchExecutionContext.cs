using System.Collections.Concurrent;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Execution;

public sealed class SearchExecutionContext
{
    public Guid SearchSessionId { get; set; }

    public RequestFingerprint Fingerprint { get; set; } = new();

    public DateTime StartedAtUtc { get; set; }

    public CancellationTokenSource LifetimeCts { get; set; } = new();

    public ConcurrentBag<Offer> OfferBuffer { get; set; } = new();

    public HashSet<string> ConnectedClients { get; set; } = new();

    public string Currency { get; set; } = "USD";

    public HashSet<string> ActiveSuppliers { get; set; } = new();

    public DateTime? CompletedAtUtc { get; set; }

    public bool IsCompleted { get; set; }

}
