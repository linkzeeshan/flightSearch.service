using FlightSearch.Domain.Entities;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Dedupe;

public sealed class OfferSignatureBuilder
{
    public OfferSignature Build(Offer offer)
    {
        // Implementation later (use route + dates + flight numbers + cabin + price band)
        return new OfferSignature { Value = $"{offer.SupplierCode}:{offer.OfferId}" };
    }
}
