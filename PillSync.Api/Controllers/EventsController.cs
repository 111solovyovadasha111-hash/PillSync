using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Handlers;

namespace PillSync.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly EventsHandler _handler;

    public EventsController(EventsHandler handler)
    {
        _handler = handler;
    }

    private string? GetCurrentUserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    [HttpGet]
    public async Task<IActionResult> GetEvents([FromQuery] DateTime? date)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var events = await _handler.GetEventsAsync(userId, date);
        return Ok(events);
    }

    [HttpPatch("{eventId}/mark")]
    public async Task<IActionResult> MarkEvent(int eventId, [FromQuery] string status)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var (success, error) = await _handler.MarkEventAsync(userId, eventId, status);
        
        if (!success) return error == "Событие не найдено." ? NotFound(new { error }) : BadRequest(new { error });
        
        return Ok(new { message = "Статус обновлён" });
    }

    [HttpGet("overdue-count")]
    public async Task<IActionResult> GetOverdueCount()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var count = await _handler.GetOverdueCountAsync(userId);
        return Ok(new { overdueCount = count });
    }
}