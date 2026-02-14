using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.Entities
{
    public class Offer
    {
        public string OfferId { get; set; } = string.Empty;

        public string SupplierCode { get; set; } = string.Empty;

        public Money Price { get; set; } = new();

        public List<Segment> Segments { get; set; } = new();

        public CabinClass CabinClass { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}
