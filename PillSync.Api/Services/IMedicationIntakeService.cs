using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Api.Services;

public interface IMedicationIntakeService
{
    Task<MedicationsIntakeResponse> GetAsync(IReadOnlyList<Medication> meds,
        CancellationToken ct = default);
}