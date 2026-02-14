using System;
using System.Collections.Generic;
using System.Text;

namespace FlightSearch.Application.Events;

public static class SearchEventTypes
{
    public const string SearchStarted = "search.started";
    public const string SupplierStarted = "supplier.started";
    public const string SupplierPartialResult = "supplier.partialResult";
    public const string SupplierCompleted = "supplier.completed";
    public const string SupplierFailed = "supplier.failed";
    public const string SearchSnapshot = "search.snapshot";
    public const string SearchCompleted = "search.completed";
}

