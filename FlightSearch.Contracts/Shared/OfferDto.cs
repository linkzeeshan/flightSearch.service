using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Shared
{
    public class OfferDto
    {
        public string OfferId { get; set; } = string.Empty;

        public string SupplierCode { get; set; } = string.Empty;

        public decimal TotalPrice { get; set; }

        public string Currency { get; set; } = string.Empty;

        public List<SegmentDto> Segments { get; set; } = new();

        public string CabinClass { get; set; } = string.Empty;
    }
}
