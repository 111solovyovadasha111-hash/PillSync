using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
namespace PillSync.Api.Ai.Pairs;
public interface IPairInteractionChecker
{
    Task<PairEvidence> CheckAsync(MedicationInput a, MedicationInput b, CancellationToken ct = default);
}