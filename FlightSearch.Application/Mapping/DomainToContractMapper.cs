using FlightSearch.Contracts.Enums;
using FlightSearch.Contracts.Shared;
using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;

namespace FlightSearch.Application.Mapping;

public sealed class DomainToContractMapper
{
    public OfferDto MapOffer(Offer offer)
    {
        return new OfferDto
        {
            OfferId = offer.OfferId,
            SupplierCode = offer.SupplierCode,
            TotalPrice = offer.TotalPrice.Amount,
            Currency = offer.TotalPrice.Currency,
            CabinClass = offer.CabinClass.ToString(),
            Segments = offer.Segments.Select(MapSegment).ToList()
        };
    }

    public SegmentDto MapSegment(FlightSearch.Domain.ValueObjects.Segment s)
    {
        return new SegmentDto
        {
            CarrierCode = s.CarrierCode,
            FlightNumber = s.FlightNumber,
            DepartureAirport = s.DepartureAirport,
            ArrivalAirport = s.ArrivalAirport,
            DepartureTimeUtc = s.DepartureTimeUtc,
            ArrivalTimeUtc = s.ArrivalTimeUtc,
            DurationMinutes = s.DurationMinutes,
            OperatingCarrierCode = s.OperatingCarrierCode,
            CabinClass = string.Empty // optional if you don’t have per-segment cabin in domain
        };
    }

    public SearchStatusDto MapSearchStatus(SearchStatus status)
        => status switch
        {
            SearchStatus.Created => SearchStatusDto.Created,
            SearchStatus.Running => SearchStatusDto.Running,
            SearchStatus.Completed => SearchStatusDto.Completed,
            SearchStatus.Timeout => SearchStatusDto.Timeout,
            SearchStatus.Failed => SearchStatusDto.Failed,
            SearchStatus.Cancelled => SearchStatusDto.Cancelled,
            SearchStatus.Expired => SearchStatusDto.Expired,
            _ => SearchStatusDto.Failed
        };

    public SupplierStatusDto MapSupplierStatus(SupplierStatus status)
        => status switch
        {
            SupplierStatus.Pending => SupplierStatusDto.Pending,
            SupplierStatus.Running => SupplierStatusDto.Running,
            SupplierStatus.Completed => SupplierStatusDto.Completed,
            SupplierStatus.Failed => SupplierStatusDto.Failed,
            SupplierStatus.TimedOut => SupplierStatusDto.TimedOut,
            _ => SupplierStatusDto.Failed
        };
}
