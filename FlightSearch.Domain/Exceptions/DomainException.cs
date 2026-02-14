using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

