using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Abstractions;

public interface IExecutionLock
{
    Task<bool> TryAcquireAsync(RequestFingerprint fingerprint, TimeSpan ttl, CancellationToken ct);
    Task ReleaseAsync(RequestFingerprint fingerprint, CancellationToken ct);
}

