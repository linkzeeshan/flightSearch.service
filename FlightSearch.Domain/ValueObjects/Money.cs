using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.ValueObjects
{
    public class Money
    {
        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;
    }
}
