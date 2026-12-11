using Microsoft.EntityFrameworkCore;
using PillSync.Ai;
using PillSync.Data;
using PillSync.Models;
using PillSync.Ai.Cache;
using PillSync.Data.Data;

namespace PillSync.Data.Repositories.Cache;

public sealed class ProductInteractionCacheRepository(AppDbContext db) : IProductInteractionCache
{
    public async Task<ProductEvidence?> GetAsync(
        string productKey, string parserVersion, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var row = await db.ProductInteractionCaches
            .Where(x => x.ProductKey == productKey
                     && x.ParserVersion == parserVersion
                     && x.ExpiresAt > now)
            .Select(x => new { x.Verdict, x.Evidence, x.SourceUrl })
            .FirstOrDefaultAsync(ct);

        if (row is null)
            return null;

        // Неизвестное значение и Unknown не отдаём: это промах кэша
        if (!Enum.TryParse<ProductVerdict>(row.Verdict, out var verdict)
            || !Enum.IsDefined(verdict)
            || verdict == ProductVerdict.Unknown)
            return null;

        return new ProductEvidence(verdict, row.Evidence, row.SourceUrl);
    }

    public async Task SetAsync(
        string productKey, ProductEvidence evidence, string parserVersion,
        DateTime expiresAtUtc, CancellationToken ct = default)
    {
        // Unknown не кэшируем
        if (evidence.Verdict == ProductVerdict.Unknown)
            return;

        RequireUtc(expiresAtUtc);

        var verdict = evidence.Verdict.ToString();
        var text = evidence.Evidence;
        var source = evidence.SourceUrl;
        var checkedAt = DateTime.UtcNow;

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO product_interaction_cache
                (product_key, verdict, evidence, source_url, parser_version, checked_at, expires_at)
            VALUES
                ({productKey}, {verdict}, {text}, {source}, {parserVersion}, {checkedAt}, {expiresAtUtc})
            ON CONFLICT (product_key) DO UPDATE SET
                verdict        = EXCLUDED.verdict,
                evidence       = EXCLUDED.evidence,
                source_url     = EXCLUDED.source_url,
                parser_version = EXCLUDED.parser_version,
                checked_at     = EXCLUDED.checked_at,
                expires_at     = EXCLUDED.expires_at
            """, ct);
    }

    private static void RequireUtc(DateTime value)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Время должно быть в UTC (DateTimeKind.Utc).", nameof(value));
    }
}
