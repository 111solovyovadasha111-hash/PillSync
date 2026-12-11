namespace PillSync.Api.Ai.Dto;
public record ProductCheckRequest(IReadOnlyList<int>? MedicationIds, string? Product);