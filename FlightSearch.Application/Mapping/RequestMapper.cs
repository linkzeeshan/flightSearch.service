using FlightSearch.Application.Features.Search;
using FlightSearch.Contracts.Requests;
using FlightSearch.Domain.Enums;
using FlightSearch.Domain.ValueObjects;

namespace FlightSearch.Application.Mapping;

public sealed class RequestMapper
{
    public StartSearchCommand MapToCommand(StartSearchRequestDto request)
    {
        return new StartSearchCommand
        {
            TripType = MapTripType(request.TripType),
            Legs = request.Legs.Select(l => new SearchLeg
            {
                Origin = l.Origin,
                Destination = l.Destination,
                DepartureDate = l.DepartureDate
            }).ToList(),
            Passengers = new PaxComposition(
                request.Passengers.Adults,
                request.Passengers.Children,
                request.Passengers.Infants),
            CabinClass = MapCabinClass(request.CabinClass),
            Currency = request.Currency,
            Suppliers = request.Suppliers
        };
    }

    public Contracts.Enums.SearchStatusDto MapSearchStatus(SearchStatus status)
    {
        return status switch
        {
            SearchStatus.Running => Contracts.Enums.SearchStatusDto.Running,
            SearchStatus.Completed => Contracts.Enums.SearchStatusDto.Completed,
            SearchStatus.Failed => Contracts.Enums.SearchStatusDto.Failed,
            SearchStatus.Timeout => Contracts.Enums.SearchStatusDto.Timeout,
            _ => Contracts.Enums.SearchStatusDto.Failed
        };
    }

    private TripType MapTripType(Contracts.Enums.TripTypeDto dto)
    {
        return dto switch
        {
            Contracts.Enums.TripTypeDto.OneWay => TripType.OneWay,
            Contracts.Enums.TripTypeDto.RoundTrip => TripType.RoundTrip,
            Contracts.Enums.TripTypeDto.MultiCity => TripType.MultiCity,
            _ => TripType.OneWay
        };
    }

    private CabinClass MapCabinClass(Contracts.Enums.CabinClassDto dto)
    {
        return dto switch
        {
            Contracts.Enums.CabinClassDto.Economy => CabinClass.Economy,
            Contracts.Enums.CabinClassDto.PremiumEconomy => CabinClass.PremiumEconomy,
            Contracts.Enums.CabinClassDto.Business => CabinClass.Business,
            Contracts.Enums.CabinClassDto.First => CabinClass.First,
            _ => CabinClass.Economy
        };
    }
}
