using PillSync.Ai.Meals;

namespace PillSync.Data.Repositories.Cache;
public interface IMealRuleCache
{
    Task<MealFact?> GetAsync(
        string activeIngredient, string releaseForm, string parserVersion,
        CancellationToken ct = default);

    // Unknown сюда не передаём: AI-часть его не кэширует
    Task SetAsync(
        string activeIngredient, string releaseForm, MealFact fact,
        string parserVersion, DateTime expiresAtUtc, CancellationToken ct = default);
}