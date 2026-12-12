using Microsoft.EntityFrameworkCore;
using PillSync.Ai;
using PillSync.Ai;
using PillSync.Data;
using PillSync.Models;

namespace PillSync.Data.Repositories.Cache;

public interface IAnalysisRepository
{
    Task<Analysis?> GetByIdAsync(string userId, int id, CancellationToken ct = default);

    Task<IReadOnlyList<Analysis>> GetAllAsync(string userId, CancellationToken ct = default);

    Task<Analysis> AddAsync(string userId, Analysis analysis, CancellationToken ct = default);

    Task<bool> UpdateAsync(string userId, Analysis analysis, CancellationToken ct = default);

    Task<bool> DeleteAsync(string userId, int id, CancellationToken ct = default);
}
