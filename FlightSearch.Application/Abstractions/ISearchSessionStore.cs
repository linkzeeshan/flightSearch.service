using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Abstractions;

public interface ISearchSessionStore
{
    Task<SearchSession?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<SearchSession?> GetByFingerprintAsync(string fingerprintValue, CancellationToken ct);

    Task CreateAsync(SearchSession session, CancellationToken ct);

    Task UpdateStatusAsync(Guid sessionId, SearchStatus status, DateTime? completedAtUtc, CancellationToken ct);

    Task AddOffersAsync(Guid sessionId, IReadOnlyList<Offer> offers, CancellationToken ct);

    Task<IReadOnlyList<Offer>> GetOffersAsync(Guid sessionId, CancellationToken ct);

    Task SetFingerprintMappingAsync(string fingerprintValue, Guid sessionId, TimeSpan ttl, CancellationToken ct);
}


