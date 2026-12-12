using System.Linq;
using Microsoft.EntityFrameworkCore;
using PillSync.Models;

namespace PillSync.Data.Repositories;

public sealed class LabMeasurementRepository : ILabMeasurementRepository
{
    private readonly AppDbContext _db;

    public LabMeasurementRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<LabMeasurement?> GetByIdAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return OwnedBy(userId)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<LabMeasurement>> GetByAnalysisIdAsync(
        string userId,
        int analysisId,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return await OwnedBy(userId)
            .AsNoTracking()
            .Where(x => x.AnalysisId == analysisId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<LabMeasurement> AddAsync(
        string userId,
        int analysisId,
        LabMeasurement measurement,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        ArgumentNullException.ThrowIfNull(measurement);

        var ownsAnalysis = await _db.Analyses
            .AnyAsync(x => x.Id == analysisId && x.UserId == userId, ct);

        if (!ownsAnalysis)
            throw new KeyNotFoundException("Анализ не найден.");

        var entity = new LabMeasurement
        {
            AnalysisId = analysisId,
            Name = measurement.Name,
            Value = measurement.Value,
            Unit = measurement.Unit,
            ReferenceMin = measurement.ReferenceMin,
            ReferenceMax = measurement.ReferenceMax
        };

        _db.LabMeasurements.Add(entity);
        await _db.SaveChangesAsync(ct);

        return entity;
    }

    public async Task<bool> UpdateAsync(
        string userId,
        LabMeasurement measurement,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        ArgumentNullException.ThrowIfNull(measurement);

        var existing = await OwnedBy(userId)
            .FirstOrDefaultAsync(x => x.Id == measurement.Id, ct);

        if (existing is null)
            return false;

        existing.Name = measurement.Name;
        existing.Value = measurement.Value;
        existing.Unit = measurement.Unit;
        existing.ReferenceMin = measurement.ReferenceMin;
        existing.ReferenceMax = measurement.ReferenceMax;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        var measurement = await OwnedBy(userId)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (measurement is null)
            return false;

        _db.LabMeasurements.Remove(measurement);
        await _db.SaveChangesAsync(ct);

        return true;
    }

    private IQueryable<LabMeasurement> OwnedBy(string userId)
    {
        return _db.LabMeasurements.Where(measurement =>
            _db.Analyses.Any(analysis =>
                analysis.Id == measurement.AnalysisId
                && analysis.UserId == userId));
    }

    private static void EnsureUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("Не указан пользователь.", nameof(userId));
    }
}