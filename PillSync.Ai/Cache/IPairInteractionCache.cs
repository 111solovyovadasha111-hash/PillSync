

namespace PillSync.Ai;

public interface IPairInteractionCache
{
    /// <summary>
    /// </summary>
    /// <param name="pairKey">строится в YandexGenSearchClient: "ингр|форма|ингр|форма", отсортировано</param>
    /// <param name="parserVersion"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<PairEvidence?> GetAsync(
        string pairKey, string parserVersion, CancellationToken ct = default);

    
    /// <summary>
    /// </summary>
    /// <param name="pairKey"></param>
    /// <param name="evidence"></param>
    /// <param name="parserVersion"></param>
    /// <param name="expiresAtUtc">задаёт ии-часть: 30 дней для Contraindicated/Caution, 7 для NotFound</param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task SetAsync(
        string pairKey, PairEvidence evidence, string parserVersion,
        DateTime expiresAtUtc, CancellationToken ct = default);
}