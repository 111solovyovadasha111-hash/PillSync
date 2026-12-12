

namespace PillSync.Ai;
public interface IProductInteractionCache
{
    /// <summary>
    /// </summary>
    /// <param name="productKey">строится в ProductCheckService: "ингр|форма|продукт"</param>
    /// <param name="parserVersion"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<ProductEvidence?> GetAsync(
        string productKey, string parserVersion, CancellationToken ct = default);

    // Unknown сюда не передаём
    Task SetAsync(
        string productKey, ProductEvidence evidence, string parserVersion,
        DateTime expiresAtUtc, CancellationToken ct = default);
}
