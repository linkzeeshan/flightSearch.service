using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.Rules;

public sealed class OfferSignatureRule
{
    // Purpose: defines what fields MUST be used to build dedupe signature.
    // Implementation will be done in Application (OfferSignatureBuilder),
    // but rule definition lives in Domain.
    public bool IncludeFlightNumbers { get; set; } = true;
    public bool IncludeTimes { get; set; } = true;
    public bool IncludeCabinClass { get; set; } = true;
    public bool IncludePriceBand { get; set; } = true;
}

