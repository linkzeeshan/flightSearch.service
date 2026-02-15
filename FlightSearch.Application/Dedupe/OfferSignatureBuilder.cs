using System.Security.Cryptography;
using System.Text;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Dedupe;

public sealed class OfferSignatureBuilder
{
    public OfferSignature Build(Offer offer)
    {
        // Build signature from: route + dates + flight numbers + cabin + price band
        // This allows deduplication of identical offers from different suppliers
        
        var parts = new List<string>
        {
            $"CABIN:{(int)offer.CabinClass}"
        };

        // Route signature: carrier-flight-origin-destination-depTime for each segment
        var segmentParts = offer.Segments
            .OrderBy(s => s.DepartureTimeUtc)
            .Select(s => $"{s.CarrierCode}{s.FlightNumber}:{s.DepartureAirport}-{s.ArrivalAirport}:{s.DepartureTimeUtc:yyyyMMddHHmm}");
        
        parts.Add($"ROUTE:{string.Join("|", segmentParts)}");

        // Price band (rounded to nearest 10 to allow minor price variations)
        var priceBand = Math.Round(offer.TotalPrice.Amount / 10) * 10;
        parts.Add($"PRICE:{priceBand}{offer.TotalPrice.Currency}");

        var combined = string.Join("::", parts);

        // Use SHA256 hash for deterministic signature
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
        var hash = Convert.ToHexString(hashBytes).ToLowerInvariant();

        return new OfferSignature { Value = hash };
    }
}
