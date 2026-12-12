using PillSync.DTO;

namespace PillSync.Ai.Dto;
public record InteractionCheckRequest(IReadOnlyList<MedicationInput> Medications);