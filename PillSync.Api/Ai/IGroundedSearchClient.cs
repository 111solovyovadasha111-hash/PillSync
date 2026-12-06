
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;

public interface IGroundedSearchClient
{
    Task<PairEvidence> CheckPairAsync(MedicationInput a, MedicationInput b, CancellationToken ct = default);
    Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default); // для вопроса о приеме относительно еды
}
