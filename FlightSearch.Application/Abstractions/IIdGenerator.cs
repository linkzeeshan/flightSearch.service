using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Application.Abstractions
{
    public interface IIdGenerator
    {
        Guid NewGuid();
    }
}
