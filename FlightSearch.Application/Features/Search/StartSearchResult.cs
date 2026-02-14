using System;
using System.Collections.Generic;
using System.Text;

using FlightSearch.Domain.Enums;

namespace FlightSearch.Application.Features.Search;

public sealed class StartSearchResult
{
    public Guid SearchSessionId { get; set; }

    public bool JoinedExisting { get; set; }

    public SearchStatus Status { get; set; }
}
