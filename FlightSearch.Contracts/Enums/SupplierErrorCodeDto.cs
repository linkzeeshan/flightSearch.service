using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Enums;

public enum SupplierErrorCodeDto
{
    Unknown = 0,
    Timeout = 1,
    NetworkError = 2,
    AuthError = 3,
    InvalidResponse = 4,
    RateLimited = 5,
    SupplierError = 6
}

