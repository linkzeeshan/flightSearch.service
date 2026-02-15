using System.Security.Cryptography;
using System.Text;
using FlightSearch.Application.Features.Search;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Fingerprinting;

public sealed class FingerprintBuilder
{
    public RequestFingerprint Build(StartSearchCommand command)
    {
        var parts = new List<string>
        {
            $"TT:{(int)command.TripType}",
            $"CC:{(int)command.CabinClass}",
            $"CUR:{command.Currency.ToUpperInvariant()}",
            $"PAX:{command.Passengers.Adults}A{command.Passengers.Children}C{command.Passengers.Infants}I"
        };

        // Legs: origin-destination-date (normalized yyyyMMdd)
        var legParts = command.Legs
            .OrderBy(l => l.DepartureDate)
            .ThenBy(l => l.Origin)
            .ThenBy(l => l.Destination)
            .Select(l => $"{l.Origin}-{l.Destination}-{l.DepartureDate:yyyyMMdd}");
        
        parts.Add($"LEGS:{string.Join("|", legParts)}");

        // Suppliers: sorted alphabetically for determinism
        var suppliers = command.Suppliers
            .Select(s => s.ToUpperInvariant())
            .OrderBy(s => s);
        
        parts.Add($"SUP:{string.Join(",", suppliers)}");

        var combined = string.Join("::", parts);

        // Use SHA256 hash for shorter, deterministic fingerprint
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
        var hash = Convert.ToHexString(hashBytes).ToLowerInvariant();

        return new RequestFingerprint
        {
            Value = hash
        };
    }
}
