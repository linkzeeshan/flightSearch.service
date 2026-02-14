using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Infrastructure.Persistence.Redis;

public sealed class RedisSearchSessionStore
{
    public string ConnectionString { get; }

    public string SessionKeyPrefix { get; }

    public string OfferKeyPrefix { get; }

    public string FingerprintKeyPrefix { get; }

    public TimeSpan SessionTtl { get; }

    public TimeSpan FingerprintTtl { get; }

    public RedisSearchSessionStore(string connectionString)
    {
        ConnectionString = connectionString;
        SessionKeyPrefix = "search:meta:";
        OfferKeyPrefix = "search:offers:";
        FingerprintKeyPrefix = "search:fingerprint:";
        SessionTtl = TimeSpan.FromMinutes(30);
        FingerprintTtl = TimeSpan.FromMinutes(5);
    }
}

