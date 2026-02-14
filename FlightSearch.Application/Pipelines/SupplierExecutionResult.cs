using FlightSearch.Domain.Entities;
using FlightSearch.Domain.Enums;

namespace FlightSearch.Application.Pipelines;

public sealed class SupplierExecutionResult
{
    public string SupplierCode { get; set; } = string.Empty;

    public SupplierStatus Status { get; set; }

    public int DurationMs { get; set; }

    public string? ErrorCode { get; set; }

    public string? ErrorMessage { get; set; }

    public List<Offer> Offers { get; set; } = new();
}
