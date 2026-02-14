using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Domain.Entities;

namespace FlightSearch.Application.Dedupe;

public interface IOfferDeduplicator
{
    IReadOnlyList<Offer> FilterNew(Guid searchSessionId, IReadOnlyList<Offer> incoming);
}

