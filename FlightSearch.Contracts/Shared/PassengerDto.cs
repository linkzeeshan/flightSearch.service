using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Contracts.Shared;

public sealed class PassengerDto
{
    /// <summary>
    /// Number of adult passengers (age 12+)
    /// </summary>
    public int Adults { get; set; }

    /// <summary>
    /// Number of child passengers (age 2–11)
    /// </summary>
    public int Children { get; set; }

    /// <summary>
    /// Number of infant passengers (under 2)
    /// </summary>
    public int Infants { get; set; }

    /// <summary>
    /// Total passengers (calculated at API layer if needed)
    /// </summary>
    public int Total => Adults + Children + Infants;
}

