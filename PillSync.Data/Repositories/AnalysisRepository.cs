using Microsoft.EntityFrameworkCore;
using PillSync.Data;
using PillSync.Data.Repositories.Cache;
using PillSync.Models;

namespace PillSync.Data.Repositories;

public sealed class AnalysisRepository : IAnalysisRepository
{
    private readonly AppDbContext _db;

    public AnalysisRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Analysis?> GetByIdAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return _db.Analyses
            .AsNoTracking()
            .FirstOrDefaultAsync(
                analysis => analysis.Id == id
                         && analysis.UserId == userId,
                ct);
    }

    public async Task<IReadOnlyList<Analysis>> GetAllAsync(
        string userId,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        return await _db.Analyses
            .AsNoTracking()
            .Where(analysis => analysis.UserId == userId)
            .OrderBy(analysis => analysis.Id)
            .ToListAsync(ct);
    }

    public async Task<Analysis> AddAsync(
        string userId,
        Analysis analysis,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        ArgumentNullException.ThrowIfNull(analysis);

        analysis.UserId = userId;

        _db.Analyses.Add(analysis);
        await _db.SaveChangesAsync(ct);

        return analysis;
    }

    public async Task<bool> UpdateAsync(
        string userId,
        Analysis analysis,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);
        ArgumentNullException.ThrowIfNull(analysis);

        var existing = await _db.Analyses
            .FirstOrDefaultAsync(
                item => item.Id == analysis.Id
                     && item.UserId == userId,
                ct);

        if (existing is null)
            return false;

        existing.Name = analysis.Name;
        existing.Date = analysis.Date;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(
        string userId,
        int id,
        CancellationToken ct = default)
    {
        EnsureUserId(userId);

        var analysis = await _db.Analyses
            .FirstOrDefaultAsync(
                item => item.Id == id
                     && item.UserId == userId,
                ct);

        if (analysis is null)
            return false;

        _db.Analyses.Remove(analysis);
        await _db.SaveChangesAsync(ct);

        return true;
    }

    private static void EnsureUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "Не указан идентификатор текущего пользователя.",
                nameof(userId));
        }
    }
}