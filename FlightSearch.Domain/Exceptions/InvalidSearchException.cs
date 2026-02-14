using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.Exceptions;

public sealed class InvalidSearchException : DomainException
{
    public InvalidSearchException(string message) : base(message) { }
}

