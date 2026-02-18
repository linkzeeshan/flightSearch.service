using System.Text.Json;
using FlightSearch.Application.Abstractions;
using FlightSearch.Application.Mapping;
using FlightSearch.Application.Orchestration;
using FlightSearch.Contracts.Requests;
using FlightSearch.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FlightSearch.Api.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly ISearchOrchestrator _orchestrator;
    private readonly IEventStream _eventStream;
    private readonly RequestMapper _mapper;
    private readonly ILogger<SearchController> _logger;

    public SearchController(
        ISearchOrchestrator orchestrator,
        IEventStream eventStream,
        RequestMapper mapper,
        ILogger<SearchController> logger)
    {
        _orchestrator = orchestrator;
        _eventStream = eventStream;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Start a new flight search
    /// POST /api/search/start
    /// </summary>
    [HttpPost("start")]
    public async Task<ActionResult<StartSearchResponseDto>> Start(
        [FromBody] StartSearchRequestDto request,
        CancellationToken ct)
    {
        try
        {
            var command = _mapper.MapToCommand(request);
            var result = await _orchestrator.StartAsync(command, ct);

            return Ok(new StartSearchResponseDto
            {
                SearchSessionId = result.SearchSessionId,
                JoinedExisting = result.JoinedExisting,
                Status = _mapper.MapSearchStatus(result.Status)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start search");
            return StatusCode(500, new { error = "Failed to start search" });
        }
    }

    /// <summary>
    /// Stream search events via Server-Sent Events (SSE)
    /// GET /api/search/{sessionId}/stream
    /// </summary>
    [HttpGet("{sessionId}/stream")]
    public async Task Stream(Guid sessionId, CancellationToken ct)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";
        Response.Headers["X-Accel-Buffering"] = "no"; // Disable nginx buffering

        try
        {
            var lastHeartbeat = DateTime.UtcNow;
            var heartbeatInterval = TimeSpan.FromSeconds(15);

            await foreach (var evt in _eventStream.SubscribeAsync(sessionId, ct))
            {
                // Send event
                var json = JsonSerializer.Serialize(evt);
                await Response.WriteAsync($"event: {evt.EventType}\n", ct);
                await Response.WriteAsync($"data: {json}\n\n", ct);
                await Response.Body.FlushAsync(ct);

                // Send heartbeat if needed
                var now = DateTime.UtcNow;
                if (now - lastHeartbeat > heartbeatInterval)
                {
                    await Response.WriteAsync(": ping\n\n", ct);
                    await Response.Body.FlushAsync(ct);
                    lastHeartbeat = now;
                }

                // Exit on search completion
                if (evt.EventType == "search.completed")
                {
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("SSE stream cancelled for session {SessionId}", sessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error streaming events for session {SessionId}", sessionId);
        }
    }
}
