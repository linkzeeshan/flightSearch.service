using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Application.Abstractions;

public interface IStreamHub
{
    Task PublishAsync(Guid searchSessionId, object @event, CancellationToken ct);

    Task SubscribeAsync(Guid searchSessionId, string connectionId, CancellationToken ct);

    Task UnsubscribeAsync(Guid searchSessionId, string connectionId, CancellationToken ct);
}


