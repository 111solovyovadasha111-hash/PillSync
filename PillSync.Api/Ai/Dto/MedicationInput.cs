namespace PillSync.Api.Ai.Dto;
public record MedicationInput(
    string Name,
    string? ActiveIngredient,
    ReleaseFormKind ReleaseForm = ReleaseFormKind.Unknown);
