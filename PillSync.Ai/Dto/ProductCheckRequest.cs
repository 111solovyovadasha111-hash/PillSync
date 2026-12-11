namespace PillSync.Ai;
public record ProductCheckRequest(IReadOnlyList<int>? MedicationIds, string? Product);