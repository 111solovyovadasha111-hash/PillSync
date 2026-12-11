using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Ai.Meals;
namespace PillSync.Api.Ai;
public interface IMealRelationResolver
{
    Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default);
}