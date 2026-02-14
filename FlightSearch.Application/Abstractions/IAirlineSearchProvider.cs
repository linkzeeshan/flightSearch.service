using FlightSearch.Application.Execution;
using FlightSearch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Application.Abstractions
{
    public interface IAirlineSearchProvider
    {
        string SupplierCode { get; }

        Task<List<Offer>> SearchAsync(SearchExecutionContext context, CancellationToken cancellationToken);
    }
}
