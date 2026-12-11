namespace PillSync.Api.Ai.Dto;
public record InteractionCheckByIdsRequest(IReadOnlyList<int> MedicationIds);