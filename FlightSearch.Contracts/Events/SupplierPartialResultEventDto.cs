using FlightSearch.Contracts.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Events
{
    public class SupplierPartialResultEventDto
    {
        public string SupplierCode { get; set; } = string.Empty;

        public List<OfferDto> Offers { get; set; } = new();
    }
}
