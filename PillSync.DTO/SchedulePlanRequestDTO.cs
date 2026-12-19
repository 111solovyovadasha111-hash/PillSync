namespace PillSync.DTO;

/// <summary>
/// Запрос на построение плана приема препаратов.
/// </summary>
public record SchedulePlanRequest(
    IReadOnlyList<MedicationInput> Medications,
    IReadOnlyList<DrugInteraction> Interactions);