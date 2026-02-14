using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Features.Search;

public sealed class StartSearchCommand
{
    public TripType TripType { get; set; }

    public CabinClass CabinClass { get; set; }

    public PaxComposition Passengers { get; set; } = new();

    public string Currency { get; set; } = "USD";

    public List<string> Suppliers { get; set; } = new();

    public List<(string Origin, string Destination, DateTime DepartureDate)> Legs { get; set; } = new();
}

