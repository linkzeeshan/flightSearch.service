using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.Concurrent;
using FlightSearch.Domain.Entities;

namespace FlightSearch.Application.Dedupe;

public sealed class OfferDeduplicator : IOfferDeduplicator
{
    private readonly OfferSignatureBuilder _signatureBuilder;

    // sessionId -> signatures
    private readonly ConcurrentDictionary<Guid, HashSet<string>> _seen = new();

    public OfferDeduplicator(OfferSignatureBuilder signatureBuilder)
    {
        _signatureBuilder = signatureBuilder;
    }

    public IReadOnlyList<Offer> FilterNew(Guid searchSessionId, IReadOnlyList<Offer> incoming)
    {
        var set = _seen.GetOrAdd(searchSessionId, _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase));

        var result = new List<Offer>(incoming.Count);
        foreach (var offer in incoming)
        {
            var sig = _signatureBuilder.Build(offer).Value;
            lock (set)
            {
                if (set.Add(sig))
                {
                    offer.Signature ??= new FlightSearch.Domain.ValueObjects.OfferSignature { Value = sig };
                    result.Add(offer);
                }
            }
        }
        return result;
    }
}

