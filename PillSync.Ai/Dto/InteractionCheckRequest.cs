using PillSync.DTO;

namespace PillSync.Ai;
public record InteractionCheckRequest(IReadOnlyList<MedicationInput> Medications);