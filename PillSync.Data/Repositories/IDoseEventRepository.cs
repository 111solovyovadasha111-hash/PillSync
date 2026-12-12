using PillSync.Models;

namespace PillSync.Data.Repositories;

public interface IDoseEventRepository
{
    Task<DoseEvent?> GetByIdAsync(
        string userId,
        int id,
        CancellationToken ct = default);

    Task<IReadOnlyList<DoseEvent>> GetForPeriodAsync(
        string userId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken ct = default);

    Task<DoseEvent> CreateAsync(
        string userId,
        int medicationId,
        DateTime scheduledAtUtc,
        CancellationToken ct = default);

    Task<bool> MarkTakenAsync(
        string userId,
        int id,
        DateTime markedAtUtc,
        CancellationToken ct = default);

    Task<bool> MarkMissedIfOverdueAsync(
        string userId,
        int id,
        DateTime nowUtc,
        CancellationToken ct = default);
}