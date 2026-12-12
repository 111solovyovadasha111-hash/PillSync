using PillSync.DTO;

namespace PillSync.Ai;
/// <summary>
/// извлекает правило приёма препарата относительно еды. (кэш - SearchApi - парс черз ии - валидация - кэш)
/// </summary>
public interface IMealRelationResolver
{
    Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default);
}