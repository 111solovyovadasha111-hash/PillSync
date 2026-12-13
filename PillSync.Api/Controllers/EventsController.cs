using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Handlers;

namespace PillSync.Api.Controllers;

/// <summary>
/// Контроллер для работы с событиями приема препаратов (календарь и отметки).
/// </summary>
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

    /// <summary>
    /// Возвращает список событий приема на указанную дату.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetEvents([FromQuery] DateTime? date)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var events = await _handler.GetEventsAsync(userId, date);
        return Ok(events);
    }

    /// <summary>
    /// Отмечает событие приема как «Принят» или «Пропущен».
    /// </summary>
    [HttpPatch("{eventId}/mark")]
    public async Task<IActionResult> MarkEvent(int eventId, [FromQuery] string status)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var (success, error) = await _handler.MarkEventAsync(userId, eventId, status);
        
        if (!success) return error == "Событие не найдено." ? NotFound(new { error }) : BadRequest(new { error });
        
        return Ok(new { message = "Статус обновлён" });
    }

    /// <summary>
    /// Возвращает количество просроченных приемов для отображения бейджика.
    /// </summary>
    [HttpGet("overdue-count")]
    public async Task<IActionResult> GetOverdueCount()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var count = await _handler.GetOverdueCountAsync(userId);
        return Ok(new { overdueCount = count });
    }
}