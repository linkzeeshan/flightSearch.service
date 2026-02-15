using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.ValueObjects
{
    public class Segment
    {
        public string CarrierCode { get; set; } = string.Empty;

        public string FlightNumber { get; set; } = string.Empty;

        public string DepartureAirport { get; set; } = string.Empty;

        public string ArrivalAirport { get; set; } = string.Empty;

        public DateTime DepartureTimeUtc { get; set; }

        public DateTime ArrivalTimeUtc { get; set; }

        public int DurationMinutes { get; set; }

        public string? OperatingCarrierCode { get; set; }
    }
}
