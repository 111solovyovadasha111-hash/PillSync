namespace PillSync.DTO;
public record InteractionCheckByIdsRequest(IReadOnlyList<int> MedicationIds);