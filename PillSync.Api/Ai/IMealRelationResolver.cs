using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;

public interface IMealRelationResolver
{
    Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default);
}