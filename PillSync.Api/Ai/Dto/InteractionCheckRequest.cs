namespace PillSync.Api.Ai.Dto;
public record InteractionCheckRequest(IReadOnlyList<MedicationInput> Medications);