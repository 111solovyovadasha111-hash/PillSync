using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
namespace PillSync.Api.Ai;
public interface IMealRelationResolver
{
    Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default);
}