using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Enums;

public enum SearchStatusDto
{
    Created = 0,
    Running = 1,
    Completed = 2,
    Timeout = 3,
    Failed = 4,
    Cancelled = 5,
    Expired = 6
}
