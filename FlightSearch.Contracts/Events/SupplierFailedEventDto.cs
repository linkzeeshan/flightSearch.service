using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Contracts.Enums;

namespace FlightSearch.Contracts.Events;

public sealed class SupplierFailedEventDto
{
    /// <summary>
    /// Airline or supplier code (e.g., AirBlue, FlyDubai)
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// Categorized failure reason
    /// </summary>
    public SupplierErrorCodeDto ErrorCode { get; set; }

    /// <summary>
    /// User-safe error message (no technical stack traces)
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Execution duration in milliseconds
    /// </summary>
    public int DurationMs { get; set; }

    /// <summary>
    /// Indicates whether this failure is retryable
    /// </summary>
    public bool IsRetryable { get; set; }

    /// <summary>
    /// Timestamp when failure occurred (UTC)
    /// </summary>
    public DateTime OccurredAtUtc { get; set; }
}

