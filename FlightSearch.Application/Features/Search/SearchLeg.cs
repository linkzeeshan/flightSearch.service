namespace FlightSearch.Application.Features.Search;

public sealed class SearchLeg
{
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
}
