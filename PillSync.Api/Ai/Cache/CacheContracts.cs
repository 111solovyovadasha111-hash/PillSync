using PillSync.Api.Ai.Dto;
using PillSync.Api.Ai.Meals;
using PillSync.Api.Ai.Pairs;
using PillSync.Api.Models;

namespace PillSync.Api.Ai;

public interface IPairInteractionCache
{
    // pairKey строится в YandexGenSearchClient: "ингр|форма|ингр|форма", отсортировано
    Task<PairEvidence?> GetAsync(
        string pairKey, string parserVersion, CancellationToken ct = default);

    // expiresAtUtc задаёт AI-часть: 30 дней для Contraindicated/Caution, 7 для NotFound.
    // checked_at = DateTime.UtcNow.
    Task SetAsync(
        string pairKey, PairEvidence evidence, string parserVersion,
        DateTime expiresAtUtc, CancellationToken ct = default);
}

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

public sealed record ProductEvidence(
    ProductVerdict Verdict,
    string? Evidence,
    string? SourceUrl);

public interface IProductInteractionCache
{
    // productKey строится в ProductCheckService: "ингр|форма|продукт"
    Task<ProductEvidence?> GetAsync(
        string productKey, string parserVersion, CancellationToken ct = default);

    // Unknown сюда не передаём: AI-часть его не кэширует
    Task SetAsync(
        string productKey, ProductEvidence evidence, string parserVersion,
        DateTime expiresAtUtc, CancellationToken ct = default);
}