using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.Entities
{
    public class SearchSession
    {
        public Guid Id { get; private set; }

        public string Fingerprint { get; private set; } = string.Empty;

        public SearchStatus Status { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public List<SupplierExecution> Suppliers { get; private set; } = new();

        public SearchSession(Guid id, string fingerprint)
        {
            Id = id;
            Fingerprint = fingerprint;
            Status = SearchStatus.Created;
            CreatedAtUtc = DateTime.UtcNow;
        }
    }
}
