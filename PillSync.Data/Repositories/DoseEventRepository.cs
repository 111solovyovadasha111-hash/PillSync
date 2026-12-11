using System.Linq;
using Microsoft.EntityFrameworkCore;
using PillSync.Models;

namespace PillSync.Data.Repositories;

public sealed class DoseEventRepository : IDoseEventRepository
{
    private readonly AppDbContext _db;

    public DoseEventRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<DoseEvent?> GetByIdAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return OwnedBy(userId)
            .AsNoTracking()
            .Include(x => x.Medication)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<DoseEvent>> GetForPeriodAsync(
        string userId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        EnsureUtc(fromUtc, nameof(fromUtc));
        EnsureUtc(toUtc, nameof(toUtc));

        if (fromUtc >= toUtc)
            throw new ArgumentException("Начало периода должно быть раньше его конца.");

        return await OwnedBy(userId)
            .AsNoTracking()
            .Include(x => x.Medication)
            .Where(x => x.ScheduledAt >= fromUtc && x.ScheduledAt < toUtc)
            .OrderBy(x => x.ScheduledAt)
            .ToListAsync(ct);
    }

    public async Task<DoseEvent> CreateAsync(
        string userId,
        int medicationId,
        DateTime scheduledAtUtc,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        EnsureUtc(scheduledAtUtc, nameof(scheduledAtUtc));

        var ownsMedication = await _db.Medications
            .AnyAsync(x => x.Id == medicationId && x.UserId == userId, ct);

        if (!ownsMedication)
            throw new KeyNotFoundException("Лекарство не найдено.");

        var doseEvent = new DoseEvent
        {
            UserId = userId,
            MedicationId = medicationId,
            ScheduledAt = scheduledAtUtc,
            Status = DoseEventStatus.Pending,
            MarkedAt = null,
            CreatedAt = DateTime.UtcNow
        };

        _db.DoseEvents.Add(doseEvent);
        await _db.SaveChangesAsync(ct);

        return doseEvent;
    }

    public async Task<bool> MarkTakenAsync(
        string userId,
        int id,
        DateTime markedAtUtc,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        EnsureUtc(markedAtUtc, nameof(markedAtUtc));

        var affected = await OwnedBy(userId)
            .Where(x => x.Id == id && x.Status == DoseEventStatus.Pending)
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(x => x.Status, DoseEventStatus.Taken)
                .SetProperty(x => x.MarkedAt, (DateTime?)markedAtUtc),
                ct);

        return affected == 1;
    }

    public async Task<bool> MarkMissedIfOverdueAsync(
        string userId,
        int id,
        DateTime nowUtc,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        EnsureUtc(nowUtc, nameof(nowUtc));

        // Событие можно отметить пропущенным, только когда
        // его время уже наступило, и оно всё ещё ожидает приёма.
        var affected = await OwnedBy(userId)
            .Where(x => x.Id == id
                     && x.Status == DoseEventStatus.Pending
                     && x.ScheduledAt <= nowUtc)
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(x => x.Status, DoseEventStatus.Missed)
                .SetProperty(x => x.MarkedAt, (DateTime?)null),
                ct);

        return affected == 1;
    }

    private IQueryable<DoseEvent> OwnedBy(string userId)
    {
        return _db.DoseEvents.Where(doseEvent =>
            doseEvent.UserId == userId
            && _db.Medications.Any(medication =>
                medication.Id == doseEvent.MedicationId
                && medication.UserId == userId));
    }

    private static void EnsureUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("Не указан пользователь.", nameof(userId));
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "Дата и время должны быть в UTC.",
                parameterName);
        }
    }
}