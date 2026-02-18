using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Dedupe;
using FlightSearch.Application.Events;
using FlightSearch.Application.Execution;
using FlightSearch.Application.Fingerprinting;
using FlightSearch.Application.Mapping;
using FlightSearch.Application.Orchestration;
using FlightSearch.Application.Pipelines;
using FlightSearch.Application.Suppliers.Coordination;
using FlightSearch.Infrastructure.Locks;
using FlightSearch.Infrastructure.Persistence;
using FlightSearch.Infrastructure.Streaming;
using FlightSearch.Infrastructure.Suppliers.Dummy;
using Scalar.AspNetCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("Content-Type");
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Redis connection
var redisConnectionString = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(redisConnectionString));

// Core abstractions
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<IIdGenerator, GuidGenerator>();

// Event streaming (SSE)
builder.Services.AddSingleton<IEventStream, InMemoryEventStream>();
builder.Services.AddSingleton<ISearchEventPublisher, SearchEventPublisher>();

// Execution infrastructure
builder.Services.AddSingleton<SearchExecutionPolicy>();
builder.Services.AddSingleton<SearchExecutionRegistry>();
builder.Services.AddSingleton<IExecutionLock, RedisExecutionLock>();
builder.Services.AddSingleton<ISearchSessionStore, RedisSearchSessionStore>();

// Search orchestration
builder.Services.AddSingleton<FingerprintBuilder>();
builder.Services.AddSingleton<OfferSignatureBuilder>();
builder.Services.AddSingleton<IOfferDeduplicator, OfferDeduplicator>();
builder.Services.AddSingleton<SnapshotDebouncer>();
builder.Services.AddSingleton<SupplierExecutor>();
builder.Services.AddSingleton<SupplierExecutionCoordinator>();
builder.Services.AddSingleton<ISearchOrchestrator, SearchOrchestrator>();

// Mappers
builder.Services.AddSingleton<DomainToContractMapper>();
builder.Services.AddSingleton<RequestMapper>();

// Dummy suppliers for testing (3 suppliers with different speeds)
builder.Services.AddSingleton<IAirlineSearchProvider>(new DummyAirlineSearchProvider(
    "FAST_AIR", minDelayMs: 300, maxDelayMs: 800, minOffers: 8, maxOffers: 12));
builder.Services.AddSingleton<IAirlineSearchProvider>(new DummyAirlineSearchProvider(
    "MEDIUM_AIR", minDelayMs: 800, maxDelayMs: 1500, minOffers: 5, maxOffers: 10));
builder.Services.AddSingleton<IAirlineSearchProvider>(new DummyAirlineSearchProvider(
    "SLOW_AIR", minDelayMs: 1500, maxDelayMs: 3000, minOffers: 3, maxOffers: 8));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Flight Search API")
               .WithTheme(ScalarTheme.Purple)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Helper implementations
public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

public class GuidGenerator : IIdGenerator
{
    public Guid NewGuid() => Guid.NewGuid();
}
