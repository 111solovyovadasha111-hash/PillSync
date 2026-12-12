using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PillSync.Models;

namespace PillSync.Data.Repositories;

public interface IMedicationRepository
{
    Task<Medication?> GetByIdAsync(string userId, int id, CancellationToken ct = default);

    Task<IReadOnlyList<Medication>> GetAllAsync(string userId, CancellationToken ct = default);

    Task<Medication> AddAsync(string userId, Medication medication, CancellationToken ct = default);

    Task<bool> UpdateAsync(string userId, Medication medication, CancellationToken ct = default);

    Task<bool> DeleteAsync(string userId, int id, CancellationToken ct = default);
}