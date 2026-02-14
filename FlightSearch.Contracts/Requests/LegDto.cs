using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Requests
{
    public sealed class LegDto
    {
        public string Origin { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;

        public DateTime DepartureDate { get; set; }
    }
}
