using Microsoft.EntityFrameworkCore;
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Ai.Pairs;

namespace PillSync.Api.Data.Cache;

public sealed class PairInteractionCacheRepository(AppDbContext db) : IPairInteractionCache
{
    public async Task<PairEvidence?> GetAsync(
        string pairKey, string parserVersion, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var row = await db.PairInteractionCaches
            .Where(x => x.PairKey == pairKey
                     && x.ParserVersion == parserVersion
                     && x.ExpiresAt > now)
            .Select(x => new { x.Verdict, x.Summary, x.SourceUrl })
            .FirstOrDefaultAsync(ct);

        if (row is null)
            return null;

        // Неизвестное значение или Unclear не отдаём: это промах кэша
        if (!Enum.TryParse<PairVerdict>(row.Verdict, out var verdict)
            || !Enum.IsDefined(verdict)
            || verdict == PairVerdict.Unclear)
            return null;

        return new PairEvidence(verdict, row.Summary ?? string.Empty, row.SourceUrl);
    }

    public async Task SetAsync(
        string pairKey, PairEvidence evidence, string parserVersion,
        DateTime expiresAtUtc, CancellationToken ct = default)
    {
        // Unclear не кэшируем
        if (evidence.Verdict == PairVerdict.Unclear)
            return;

        RequireUtc(expiresAtUtc);

        var verdict = evidence.Verdict.ToString();
        var summary = evidence.Summary;
        var source = evidence.SourceUrl;
        var checkedAt = DateTime.UtcNow;

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO pair_interaction_cache
                (pair_key, verdict, summary, source_url, parser_version, checked_at, expires_at)
            VALUES
                ({pairKey}, {verdict}, {summary}, {source}, {parserVersion}, {checkedAt}, {expiresAtUtc})
            ON CONFLICT (pair_key) DO UPDATE SET
                verdict        = EXCLUDED.verdict,
                summary        = EXCLUDED.summary,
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
