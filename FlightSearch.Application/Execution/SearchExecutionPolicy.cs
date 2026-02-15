using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Application.Execution;

public sealed class SearchExecutionPolicy
{
    public TimeSpan GlobalTimeout { get; set; } = TimeSpan.FromSeconds(20);

    public TimeSpan SupplierTimeout { get; set; } = TimeSpan.FromSeconds(12);

    public int MaxParallelSuppliers { get; set; } = 6;

    // Lock TTL must be > GlobalTimeout + buffer for cleanup
    public TimeSpan ExecutionLockTtl { get; set; } = TimeSpan.FromSeconds(30);

    public TimeSpan SnapshotDebounce { get; set; } = TimeSpan.FromMilliseconds(350);
}

