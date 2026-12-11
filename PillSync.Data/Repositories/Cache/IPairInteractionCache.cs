using PillSync.Ai;

namespace PillSync.Data.Repositories.Cache;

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