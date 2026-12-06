using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PillSync.Api.Data;
using PillSync.Api.Models;

namespace PillSync.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EventsController(AppDbContext context)
    {
        _context = context;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    }

    // 6. PATCH: Отметить приём (Принят / Пропущен)
    [HttpPatch("{eventId}/mark")]
    public async Task<IActionResult> MarkEvent(int eventId, [FromQuery] string status)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        // Ищем событие по ID и проверяем, что оно принадлежит этому пользователю
        var doseEvent = await _context.DoseEvents
            .FirstOrDefaultAsync(e => e.Id == eventId && e.UserId == userId);

        if (doseEvent == null) 
            return NotFound(new { error = "Событие не найдено." });

        // Проверяем, что статус передан корректно (Taken или Missed)
        if (!Enum.TryParse<DoseEventStatus>(status, true, out var newStatus) || newStatus == DoseEventStatus.Pending)
            return BadRequest(new { error = "Некорректный статус. Используйте Taken или Missed." });

        // Меняем статус и записываем время отметки
        doseEvent.Status = newStatus;
        doseEvent.MarkedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Статус обновлён", newStatus = doseEvent.Status.ToString() });
    }
}