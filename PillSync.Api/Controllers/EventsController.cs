using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Services;

namespace PillSync.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    private string? GetCurrentUserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    // Получить события на конкретную дату (для календаря)
    [HttpGet]
    public async Task<IActionResult> GetEvents([FromQuery] DateTime? date)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var targetDate = date ?? DateTime.UtcNow; // Если дата не передана, берем сегодня
        var events = await _eventService.GetEventsForDateAsync(userId, targetDate);
        return Ok(events);
    }

    // Отметить прием (Принят / Пропущен)
    [HttpPatch("{eventId}/mark")]
    public async Task<IActionResult> MarkEvent(int eventId, [FromQuery] string status)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        try
        {
            var success = await _eventService.MarkEventAsync(userId, eventId, status);
            if (!success) return NotFound(new { error = "Событие не найдено." });
            
            return Ok(new { message = "Статус обновлён" });
        }
        catch (ArgumentException ex)
        {
            // Правильная обработка ошибок: возвращаем 400 Bad Request
            return BadRequest(new { error = ex.Message });
        }
    }
    
    // Получить количество просроченных приемов (для бейджика)
    [HttpGet("overdue-count")]
    public async Task<IActionResult> GetOverdueCount()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var count = await _eventService.GetOverdueCountAsync(userId);
        return Ok(new { overdueCount = count });
    }
}