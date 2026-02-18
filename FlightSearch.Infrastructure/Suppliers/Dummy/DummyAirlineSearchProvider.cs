using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Execution;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Infrastructure.Suppliers.Dummy;

public sealed class DummyAirlineSearchProvider : IAirlineSearchProvider
{
    private readonly string _supplierCode;
    private readonly int _minDelayMs;
    private readonly int _maxDelayMs;
    private readonly int _minOffers;
    private readonly int _maxOffers;
    private readonly Random _random = new();

    public DummyAirlineSearchProvider(
        string supplierCode,
        int minDelayMs = 300,
        int maxDelayMs = 2000,
        int minOffers = 5,
        int maxOffers = 15)
    {
        _supplierCode = supplierCode;
        _minDelayMs = minDelayMs;
        _maxDelayMs = maxDelayMs;
        _minOffers = minOffers;
        _maxOffers = maxOffers;
    }

    public string SupplierCode => _supplierCode;

    public async Task<List<Offer>> SearchAsync(
        SearchExecutionContext context,
        CancellationToken ct)
    {
        // Simulate network delay
        var delay = _random.Next(_minDelayMs, _maxDelayMs);
        await Task.Delay(delay, ct);

        // Generate random offers
        var offerCount = _random.Next(_minOffers, _maxOffers);
        var offers = new List<Offer>();

        for (int i = 0; i < offerCount; i++)
        {
            var basePrice = _random.Next(200, 1500);
            var price = basePrice + (_random.NextDouble() * 100);

            var offer = new Offer
            {
                OfferId = $"{_supplierCode}-{Guid.NewGuid():N}",
                SupplierCode = _supplierCode,
                TotalPrice = new Money
                {
                    Amount = (decimal)price,
                    Currency = context.Currency ?? "USD"
                },
                CabinClass = CabinClass.Economy,
                Segments = new List<Segment>
                {
                    new Segment
                    {
                        CarrierCode = GetRandomCarrier(),
                        FlightNumber = _random.Next(100, 9999).ToString(),
                        DepartureAirport = "JFK",
                        ArrivalAirport = "LAX",
                        DepartureTimeUtc = DateTime.UtcNow.AddDays(7),
                        ArrivalTimeUtc = DateTime.UtcNow.AddDays(7).AddHours(5),
                        DurationMinutes = 300,
                        OperatingCarrierCode = GetRandomCarrier()
                    }
                }
            };

            offers.Add(offer);
        }

        return offers;
    }

    private string GetRandomCarrier()
    {
        var carriers = new[] { "AA", "UA", "DL", "BA", "LH", "AF", "EK" };
        return carriers[_random.Next(carriers.Length)];
    }
}
