using System;
using System.Collections.Generic;
using System.Text;
using FlightSearch.Domain.Enums;

namespace FlightSearch.Domain.Entities
{
    public class SupplierExecution
    {
        public string SupplierCode { get; set; } = string.Empty;

        public SupplierStatus Status { get; set; }

        public DateTime? StartedAtUtc { get; set; }

        public DateTime? CompletedAtUtc { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
