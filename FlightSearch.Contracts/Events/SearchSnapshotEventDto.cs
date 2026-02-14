using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Events;

using FlightSearch.Contracts.Shared;

public class SearchSnapshotEventDto
{
    public List<OfferDto> Offers { get; set; } = new();

    public int TotalOffers { get; set; }

    public int CompletedSuppliers { get; set; }

    public int FailedSuppliers { get; set; }
}

