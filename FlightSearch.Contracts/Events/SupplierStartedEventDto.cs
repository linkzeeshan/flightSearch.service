using FlightSearch.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Events;

public sealed class SupplierStartedEventDto
{
    /// <summary>
    /// Airline or supplier identifier (e.g., AirBlue, FlyDubai)
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when execution started
    /// </summary>
    public DateTime StartedAtUtc { get; set; }

    /// <summary>
    /// Current status of the supplier
    /// </summary>
    public SupplierStatusDto Status { get; set; } = SupplierStatusDto.Running;
}

