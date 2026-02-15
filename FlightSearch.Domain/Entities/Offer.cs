using System;
using System.Collections.Generic;
using System.Text;
using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Domain.Entities
{
    public class Offer
    {
        public string OfferId { get; set; } = string.Empty;

        public string SupplierCode { get; set; } = string.Empty;

        public Money TotalPrice { get; set; } = new();

        public List<Segment> Segments { get; set; } = new();

        public CabinClass CabinClass { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public ValueObjects.OfferSignature? Signature { get; set; }
    }
}
