

namespace PillSync.Ai;
public interface IMealRuleCache
{
    Task<MealFact?> GetAsync(
        string activeIngredient, string releaseForm, string parserVersion,
        CancellationToken ct = default);

    // Unknown сюда не передаём 
    Task SetAsync(
        string activeIngredient, string releaseForm, MealFact fact,
        string parserVersion, DateTime expiresAtUtc, CancellationToken ct = default);
}