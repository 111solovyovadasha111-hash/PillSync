using Microsoft.EntityFrameworkCore;
using PillSync.Ai;
using PillSync.Ai.Meals;
using PillSync.Data;
using PillSync.Data.Data;
using PillSync.Models;

namespace PillSync.Data.Repositories.Cache;

public sealed class MealRuleCacheRepository(AppDbContext db) : IMealRuleCache
{
    public async Task<MealFact?> GetAsync(
        string activeIngredient, string releaseForm, string parserVersion,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var row = await db.MealRuleCaches
            .Where(x => x.ActiveIngredient == activeIngredient
                     && x.ReleaseForm == releaseForm
                     && x.ParserVersion == parserVersion
                     && x.ExpiresAt > now)
            .Select(x => new { x.Relation, x.OffsetMinutes, x.SourceUrl })
            .FirstOrDefaultAsync(ct);

        if (row is null)
            return null;

        if (!Enum.TryParse<MealRelation>(row.Relation, out var relation)
            || !Enum.IsDefined(relation)
            || relation == MealRelation.Unknown
            || row.OffsetMinutes is < 0 or > 240)
            return null;

        return new MealFact(relation, row.OffsetMinutes, row.SourceUrl);
    }

    public async Task SetAsync(
        string activeIngredient, string releaseForm, MealFact fact,
        string parserVersion, DateTime expiresAtUtc, CancellationToken ct = default)
    {
        // Unknown не кэшируем
        if (fact.Relation == MealRelation.Unknown)
            return;

        RequireUtc(expiresAtUtc);

        var relation = fact.Relation.ToString();

        // Смещение имеет смысл только для до/после еды
        var offset = fact.Relation is MealRelation.BeforeMeal or MealRelation.AfterMeal
            ? fact.OffsetMinutes
            : 0;

        var sourceUrl = fact.SourceUrl;
        var checkedAt = DateTime.UtcNow;

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO meal_rule_cache
                (active_ingredient, release_form, relation, offset_minutes,
                 source_url, parser_version, checked_at, expires_at)
            VALUES
                ({activeIngredient}, {releaseForm}, {relation}, {offset},
                 {sourceUrl}, {parserVersion}, {checkedAt}, {expiresAtUtc})
            ON CONFLICT (active_ingredient, release_form) DO UPDATE SET
                relation       = EXCLUDED.relation,
                offset_minutes = EXCLUDED.offset_minutes,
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
