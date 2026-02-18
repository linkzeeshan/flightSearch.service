using FlightSearch.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Events
{
    public class SearchEventDto
    {
        public string Type { get; set; } = string.Empty;
        
        public string EventType { get; set; } = string.Empty;

        public Guid SearchSessionId { get; set; }

        public DateTime TimestampUtc { get; set; }

        public object? Payload { get; set; }
        public SupplierErrorCodeDto ErrorCode { get; set; }

    }
}
