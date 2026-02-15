using FlightSearch.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Events
{
    public class SupplierCompletedEventDto
    {
        public string SupplierCode { get; set; } = string.Empty;

        public int DurationMs { get; set; }

        public DateTime CompletedAtUtc { get; set; }

        public SupplierStatusDto Status { get; set; }
    }
}
