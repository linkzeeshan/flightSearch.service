using FlightSearch.Contracts.Enums;
using FlightSearch.Contracts.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Requests
{

    public sealed class StartSearchRequestDto
    {
        public TripTypeDto TripType { get; set; }

        public List<LegDto> Legs { get; set; } = new();

        public PassengerDto Passengers { get; set; } = new();

        public CabinClassDto CabinClass { get; set; }

        public string Currency { get; set; } = "USD";

        public List<string> Suppliers { get; set; } = new();

        public bool ReturnFullResponse { get; set; }
    }

}
