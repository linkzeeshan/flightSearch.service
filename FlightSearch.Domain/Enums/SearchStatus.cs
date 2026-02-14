using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.Enums
{
    public enum SearchStatus
    {
        Created,
        Running,
        Completed,
        Timeout,
        Failed,
        Cancelled,
        Expired
    }
}
