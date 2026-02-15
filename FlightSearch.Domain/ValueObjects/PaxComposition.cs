using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Domain.ValueObjects;

public sealed class PaxComposition
{
    public int Adults { get; set; }
    public int Children { get; set; }
    public int Infants { get; set; }

    public int Total => Adults + Children + Infants;

    public PaxComposition()
    {
        Adults = 1;
        Children = 0;
        Infants = 0;
    }

    public PaxComposition(int adults, int children, int infants)
    {
        if (adults < 0) throw new ArgumentException("Adults cannot be negative", nameof(adults));
        if (children < 0) throw new ArgumentException("Children cannot be negative", nameof(children));
        if (infants < 0) throw new ArgumentException("Infants cannot be negative", nameof(infants));
        if (adults == 0 && children == 0 && infants == 0)
            throw new ArgumentException("At least one passenger is required");

        Adults = adults;
        Children = children;
        Infants = infants;
    }
}
