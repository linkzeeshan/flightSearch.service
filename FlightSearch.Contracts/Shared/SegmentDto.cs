using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Shared;

public sealed class SegmentDto
{
    /// <summary>
    /// Airline carrier code (e.g., EK, PK)
    /// </summary>
    public string CarrierCode { get; set; } = string.Empty;

    /// <summary>
    /// Flight number (e.g., 612)
    /// </summary>
    public string FlightNumber { get; set; } = string.Empty;

    /// <summary>
    /// Departure airport IATA code (e.g., DXB)
    /// </summary>
    public string DepartureAirport { get; set; } = string.Empty;

    /// <summary>
    /// Arrival airport IATA code (e.g., LHE)
    /// </summary>
    public string ArrivalAirport { get; set; } = string.Empty;

    /// <summary>
    /// Departure time in UTC
    /// </summary>
    public DateTime DepartureTimeUtc { get; set; }

    /// <summary>
    /// Arrival time in UTC
    /// </summary>
    public DateTime ArrivalTimeUtc { get; set; }

    /// <summary>
    /// Flight duration in minutes
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Indicates whether this segment is operated by a different airline
    /// </summary>
    public string? OperatingCarrierCode { get; set; }

    /// <summary>
    /// Cabin class for this segment
    /// </summary>
    public string CabinClass { get; set; } = string.Empty;
}

