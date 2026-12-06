using Microsoft.EntityFrameworkCore;
using PillSync.Api.Data;
using PillSync.Api.Models;
using PillSync.Api.Models.Dtos;

namespace PillSync.Api.Services;

public class EventService : IEventService
{
    private readonly AppDbContext _context;

    public EventService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DoseEventDto>> GetEventsForDateAsync(string userId, DateTime date)
    {
        // 1. Приводим дату к UTC (чтобы PostgreSQL не ругался)
        var utcDate = date.Kind == DateTimeKind.Unspecified 
            ? DateTime.SpecifyKind(date, DateTimeKind.Utc) 
            : date.ToUniversalTime();

        // 2. Вычисляем начало и конец дня в UTC
        var startOfDay = utcDate.Date;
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
            ScheduledAt = e.ScheduledAt,
            Status = e.Status == DoseEventStatus.Pending && e.ScheduledAt < now 
                ? "Overdue" 
                : e.Status.ToString(),
            MedicationName = e.Medication!.Name,
            Dose = $"{e.Medication.Dose} {e.Medication.DoseUnit}"
        }).ToList();
    }

    public async Task<bool> MarkEventAsync(string userId, int eventId, string status)
    {
        // Валидация входных данных (защита от дурака)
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