namespace PillSync.Api.Services;

public interface IOwnedMedicationLoader
{
    Task<MedicationLoadResult> LoadAsync(string userId, IReadOnlyList<int>? ids,
        CancellationToken ct = default);
}