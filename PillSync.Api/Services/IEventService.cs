using PillSync.DTO;

namespace PillSync.Api.Services;

/// <summary>
/// Сервис для работы с событиями приема препаратов.
/// </summary>
public interface IEventService
{
    /// <summary>
    /// Возвращает список событий приема на указанную дату.
    /// </summary>
    /// <returns>Список событий с рассчитанным статусом.</returns>
    Task<List<DoseEventDto>> GetEventsForDateAsync(string userId, DateTime date);

    /// <summary>
    /// Отмечает событие приема как «Принят» или «Пропущен».
    /// </summary>
    /// <returns>true, если событие найдено и обновлено; иначе false.</returns>
    Task<bool> MarkEventAsync(string userId, int eventId, string status);

    /// <summary>
    /// Возвращает количество просроченных приемов (для бейджика).
    /// </summary>
    /// <returns>Количество событий со статусом Pending, время которых уже прошло.</returns>
    Task<int> GetOverdueCountAsync(string userId);
}