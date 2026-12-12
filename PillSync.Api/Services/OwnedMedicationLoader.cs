using Microsoft.EntityFrameworkCore;
using PillSync.Data;

namespace PillSync.Api.Services;

public sealed class OwnedMedicationLoader(AppDbContext db) : IOwnedMedicationLoader
{
    public const int MaxMedications = 6;

    public async Task<MedicationLoadResult> LoadAsync(string userId, IReadOnlyList<int>? ids,
        CancellationToken ct = default)
    {
        var distinct = ids?.Distinct().ToList() ?? [];

        if (distinct.Count == 0)
            return MedicationLoadResult.Fail(MedicationLoadError.NoIds);

        if (distinct.Count > MaxMedications)
            return MedicationLoadResult.Fail(MedicationLoadError.TooMany);

        var meds = await db.Medications
            .Where(m => m.UserId == userId && distinct.Contains(m.Id))
            .AsNoTracking()
            .ToListAsync(ct);

        // чужой и несуществующий id неотличимы: оба дают NotFound
        return meds.Count != distinct.Count
            ? MedicationLoadResult.Fail(MedicationLoadError.NotFound)
            : MedicationLoadResult.Ok(meds);
    }
}