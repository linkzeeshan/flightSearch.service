using System;
using System.Collections.Generic;
using System.Text;
using FlightSearch.Domain.Enums;

namespace FlightSearch.Domain.Entities
{
    public class SearchSession
    {
        public Guid Id { get; private set; }

        public string Fingerprint { get; private set; } = string.Empty;

        public SearchStatus Status { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime? CompletedAtUtc { get; private set; }

        public List<SupplierExecution> Suppliers { get; private set; } = new();

        private SearchSession() { }

        public static SearchSession Create(Guid id, string fingerprint, DateTime createdAtUtc)
        {
            return new SearchSession
            {
                Id = id,
                Fingerprint = fingerprint,
                Status = SearchStatus.Running,
                CreatedAtUtc = createdAtUtc
            };
        }

        public void UpdateStatus(SearchStatus status, DateTime? completedAtUtc = null)
        {
            Status = status;
            if (completedAtUtc.HasValue)
            {
                CompletedAtUtc = completedAtUtc;
            }
        }

        public void AddSupplier(SupplierExecution supplier)
        {
            Suppliers.Add(supplier);
        }
    }
}
