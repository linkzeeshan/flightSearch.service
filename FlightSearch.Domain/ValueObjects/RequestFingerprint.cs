using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.ValueObjects;

public sealed class RequestFingerprint
{
    public string Value { get; set; } = string.Empty;
}

