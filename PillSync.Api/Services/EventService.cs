using Microsoft.EntityFrameworkCore;
using PillSync.Data;
using PillSync.Models;
using PillSync.DTO;

namespace PillSync.Api.Services;

/// <summary>
/// Сервис для работы с событиями приема препаратов (экран «Приём», календарь, уведомления).
/// </summary>
public class EventService : IEventService
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Смещение часового пояса Екатеринбурга (UTC+5).
    /// </summary>
    private static readonly TimeSpan EkbOffset = TimeSpan.FromHours(5);

    public EventService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список событий приема на указанную дату (с учетом часового пояса Екатеринбурга).
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="date">Дата, за которую нужно получить события.</param>
    /// <returns>Список событий с рассчитанным статусом (включая Overdue).</returns>
    public async Task<List<DoseEventDto>> GetEventsForDateAsync(string userId, DateTime date)
    {
        // 1. Приводим входную дату к UTC
        var utcDate = date.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(date, DateTimeKind.Utc)
            : date.ToUniversalTime();

        // 2. Вычисляем границы дня по Екатеринбургу, переведенные в UTC
        // Если пользователь просит "10 декабря", то по ЕКБ это с 19:00 UTC 9 декабря до 19:00 UTC 10 декабря.
        var startOfDay = utcDate.Date.Subtract(EkbOffset);
        var endOfDay = startOfDay.AddDays(1);

        var events = await _context.DoseEvents
            .Include(e => e.Medication)
            .Where(e => e.UserId == userId && e.ScheduledAt >= startOfDay && e.ScheduledAt < endOfDay)
            .OrderBy(e => e.ScheduledAt)
            .ToListAsync();

        var now = DateTime.UtcNow;

        return events.Select(e => new DoseEventDto
        {
            Id = e.Id,
            // 3. Возвращаем время на фронтенд снова в ЕКБ, чтобы Света его правильно отрисовала
            ScheduledAt = e.ScheduledAt.Add(EkbOffset),
            // Проверка на Overdue (сравниваем в UTC)
            Status = e.Status == DoseEventStatus.Pending && e.ScheduledAt < now
                ? "Overdue"
                : e.Status.ToString(),
            MedicationName = e.Medication!.Name,
            Dose = $"{e.Medication.Dose} {e.Medication.DoseUnit}"
        }).ToList();
    }

    /// <summary>
    /// Отмечает событие приема как «Принят» или «Пропущен».
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="eventId">Идентификатор события.</param>
    /// <param name="status">Новый статус (Taken или Missed).</param>
    /// <returns>true, если событие найдено и обновлено; иначе false.</returns>
    /// <exception cref="ArgumentException">Выбрасывается при некорректном статусе.</exception>
    public async Task<bool> MarkEventAsync(string userId, int eventId, string status)
    {
        // Валидация входных данных
        if (!Enum.TryParse<DoseEventStatus>(status, true, out var newStatus) || newStatus == DoseEventStatus.Pending)
            throw new ArgumentException("Некорректный статус. Используйте Taken или Missed.");

        var doseEvent = await _context.DoseEvents
            .FirstOrDefaultAsync(e => e.Id == eventId && e.UserId == userId);

        if (doseEvent == null) return false;

        doseEvent.Status = newStatus;
        doseEvent.MarkedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Возвращает количество просроченных приемов (для бейджика на экране).
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <returns>Количество событий со статусом Pending, время которых уже прошло.</returns>
    public async Task<int> GetOverdueCountAsync(string userId)
    {
        var now = DateTime.UtcNow;

        // Считаем только те события, которые Ожидаются (Pending), 
        // но время их уже прошло (меньше текущего момента)
        return await _context.DoseEvents
            .CountAsync(e => e.UserId == userId
                             && e.Status == DoseEventStatus.Pending
                             && e.ScheduledAt < now);
    }
}