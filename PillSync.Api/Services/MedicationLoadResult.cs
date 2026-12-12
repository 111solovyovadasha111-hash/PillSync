using PillSync.Models;

namespace PillSync.Api.Services;

public sealed record MedicationLoadResult(IReadOnlyList<Medication>? Medications, MedicationLoadError Error)
{
    public bool IsSuccess => Error == MedicationLoadError.None;

    public static MedicationLoadResult Ok(IReadOnlyList<Medication> meds) =>
        new(meds, MedicationLoadError.None);

    public static MedicationLoadResult Fail(MedicationLoadError error) =>
        new(null, error);
}