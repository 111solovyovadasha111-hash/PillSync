using PillSync.Ai.Cache;

namespace PillSync.Data.Repositories.Cache;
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
