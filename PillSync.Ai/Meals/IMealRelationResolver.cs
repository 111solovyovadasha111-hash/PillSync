
namespace PillSync.Ai;
/// <summary>
/// извлекает правило приёма препарата относительно еды. (searchApi -> парс ответа через ии)
/// </summary>
public interface IMealRelationResolver
{
    Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default);
}