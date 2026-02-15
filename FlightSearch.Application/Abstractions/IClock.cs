using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Application.Abstractions
{
    public interface IClock
    {
        DateTime UtcNow { get; }
    }
}
