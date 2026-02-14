using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Application.Features.Search;

namespace FlightSearch.Application.Orchestration;

public interface ISearchOrchestrator
{
    Task<StartSearchResult> StartAsync(StartSearchCommand command, CancellationToken ct);

    Task AttachClientAsync(Guid searchSessionId, string connectionId, CancellationToken ct);
}

