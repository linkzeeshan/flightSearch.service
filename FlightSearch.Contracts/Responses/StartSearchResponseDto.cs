using FlightSearch.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Responses
{
    public class StartSearchResponseDto
    {
        public Guid SearchSessionId { get; set; }

        public bool JoinedExisting { get; set; }

        public SearchStatusDto Status { get; set; }
    }
}
