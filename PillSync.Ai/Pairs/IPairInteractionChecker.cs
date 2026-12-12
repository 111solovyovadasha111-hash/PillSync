using PillSync.DTO;

namespace PillSync.Ai;
public interface IPairInteractionChecker
{
    Task<PairEvidence> CheckAsync(MedicationInput a, MedicationInput b, CancellationToken ct = default);
}