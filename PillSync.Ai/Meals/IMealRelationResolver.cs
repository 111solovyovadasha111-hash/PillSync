using PillSync.DTO;

namespace PillSync.Ai;
public interface IMealRelationResolver
{
    Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default);
}