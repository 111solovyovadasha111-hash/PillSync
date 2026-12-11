using PillSync.Models;

namespace PillSync.Ai;
public record MedicationInput(
    string Name,
    string? ActiveIngredient,
    ReleaseFormKind ReleaseForm = ReleaseFormKind.Unknown);
