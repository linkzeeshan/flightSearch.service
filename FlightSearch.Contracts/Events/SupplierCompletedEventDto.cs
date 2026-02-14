using FlightSearch.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Events
{
    public class SupplierCompletedEventDto
    {
        public SearchStatusDto FinalStatus { get; set; }

        public List<string> TimedOutSuppliers { get; set; } = new();

        public List<string> FailedSuppliers { get; set; } = new();

        public int TotalOffers { get; set; }
    }
}
