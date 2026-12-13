using PillSync.Api.Services;
using PillSync.DTO;

namespace PillSync.Api.Handlers;

/// <summary>
/// Обработчик операций с событиями приема препаратов.
/// </summary>
public class EventsHandler
{
    private readonly IEventService _eventService;

    public EventsHandler(IEventService eventService)
    {
        _eventService = eventService;
    }

    /// <summary>
    /// Получить события на конкретную дату.
    /// </summary>
    public async Task<List<DoseEventDto>> GetEventsAsync(string userId, DateTime? date)
    {
        var targetDate = date ?? DateTime.UtcNow;
        return await _eventService.GetEventsForDateAsync(userId, targetDate);
    }

    /// <summary>
    /// Отметить прием (Принят / Пропущен).
    /// </summary>
    public async Task<(bool Success, string? Error)> MarkEventAsync(string userId, int eventId, string status)
    {
        try
        {
            var success = await _eventService.MarkEventAsync(userId, eventId, status);
            return success ? (true, null) : (false, "Событие не найдено.");
        }
        catch (ArgumentException ex)
        {
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// Получить количество просроченных приемов.
    /// </summary>
    public async Task<int> GetOverdueCountAsync(string userId)
    {
        return await _eventService.GetOverdueCountAsync(userId);
    }
}