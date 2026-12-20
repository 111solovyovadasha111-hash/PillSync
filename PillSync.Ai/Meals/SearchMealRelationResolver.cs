
﻿using Microsoft.Extensions.Logging;
using PillSync.DTO;
using PillSync.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;


namespace PillSync.Ai;


public class SearchMealRelationResolver(
    ISearchApiClient search,
    ILlmCompletion llm,
    IMealRuleCache cache,
    ILogger<SearchMealRelationResolver> log) : IMealRelationResolver
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromDays(30);

    public async Task<MealFact> ResolveAsync(MedicationInput m, CancellationToken ct = default)
    {
        var inn = ReleaseFormText.Ingredient(m).ToLowerInvariant();
        var formKey = ReleaseFormText.Form(m);
        var formText = ReleaseFormText.Description(m.ReleaseForm);

        var cached = await ReadCacheAsync(inn, formKey, ct);
        if (cached is not null)
            return cached;

        SearchAnswer answer;
        try
        {
            answer = await search.AskAsync(MealRulePrompt.Question(inn, formText), ct);
            Console.WriteLine(answer);
        }
        catch (AiUnavailableException)
        {
            return UnknownFact("search-unavailable", null);
        }

        var content = answer.Content;
        if (content is null)
            return UnknownFact("no-content", answer.Source);

        string? json;
        try
        {
            json = await llm.CompleteAsync(
                MealRulePrompt.Instructions,
                MealRulePrompt.User(inn, formText, content),
                ct);
            Console.WriteLine(json);
        }
        catch (AiUnavailableException)
        {
            return UnknownFact("llm-unavailable", null);
        }

        var check = MealRelationValidator.Validate(json, content, answer.Source, inn, m.ReleaseForm);
        if (check.Reason is { } reason)
        {
            log.LogInformation("[MealRule] Unknown: {Code}", reason);
            return check.Fact;
        }

        if (check.Fact.Relation != MealRelation.Unknown)
            await WriteCacheAsync(inn, formKey, check.Fact, ct);

        return check.Fact;
    }

    private MealFact UnknownFact(string code, string? source)
    {
        log.LogInformation("[MealRule] Unknown: {Code}", code);
        return new MealFact(MealRelation.Unknown, 0, source);
    }

    private async Task<MealFact?> ReadCacheAsync(string inn, string form, CancellationToken ct)
    {
        try
        {
            return await cache.GetAsync(inn, form, CacheVersions.Meal, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Meal cache read failed: {Type}", ex.GetType().Name);
            return null;
        }
    }

    private async Task WriteCacheAsync(string inn, string form, MealFact fact, CancellationToken ct)
    {
        try
        {
            await cache.SetAsync(inn, form, fact, CacheVersions.Meal, DateTime.UtcNow.Add(CacheTtl), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Meal cache write failed: {Type}", ex.GetType().Name);
        }
    }
}