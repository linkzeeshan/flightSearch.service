using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Application.Execution;
using FlightSearch.Domain.Entities;

namespace FlightSearch.Application.Suppliers.Abstractions;

public interface IAirlineSearchProvider
{
    string SupplierCode { get; }

    Task<IReadOnlyList<Offer>> SearchAsync(
        SearchExecutionContext context,
        CancellationToken ct);
}

