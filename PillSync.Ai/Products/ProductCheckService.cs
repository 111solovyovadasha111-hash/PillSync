
﻿using Microsoft.Extensions.Logging;
using PillSync.Models;
using System.Text.RegularExpressions;
using PillSync.DTO;

namespace PillSync.Ai;


public class ProductCheckService(
    ISearchApiClient search,
    ILlmCompletion llm,
    IProductInteractionCache productCache,
    ILogger<ProductCheckService> log) : IProductCheckService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromDays(7);

    public async Task<ProductCheckResult> CheckAsync(
        string product, IReadOnlyList<MedicationInput> meds, CancellationToken ct = default)
    {
        var findings = new List<ProductFinding>(meds.Count);
        foreach (var m in meds) 
            findings.Add(await CheckOneAsync(product, m, ct));

        return new ProductCheckResult(Aggregate(findings), findings);
    }


    /// <summary>
    /// худший результат побеждает и не разрешает неизвестное
    /// </summary>
    public static ProductVerdict Aggregate(IReadOnlyCollection<ProductFinding> findings)
    {
        if (findings.Count == 0) return ProductVerdict.Unknown;

        var v = findings.Select(f => f.Verdict).ToHashSet();
        if (v.Contains(ProductVerdict.Forbidden)) return ProductVerdict.Forbidden;
        if (v.Contains(ProductVerdict.Unknown)) return ProductVerdict.Unknown;
        if (v.Contains(ProductVerdict.Limited)) return ProductVerdict.Limited;
        return ProductVerdict.Allowed;
    }

    /// <summary>
    /// проверка одной пары продукт-препарат (кэш-SearchApi-ии-валидация-кэш)
    /// </summary>
    private async Task<ProductFinding> CheckOneAsync(string product, MedicationInput m, CancellationToken ct)
    {
        var inn = ReleaseFormText.Ingredient(m);
        var formText = ReleaseFormText.Description(m.ReleaseForm);
        var key = ProductKey(m, product);

        var cached = await ReadCacheAsync(key, ct);
        if (cached is not null)
            return new ProductFinding(m.Name, cached.Verdict, cached.Evidence, cached.SourceUrl);

        SearchAnswer answer;
        try
        {
            answer = await search.AskAsync(ProductPrompt.Question(product, inn, formText), ct);
            Console.WriteLine(answer);
        }
        catch (AiUnavailableException)
        {
            return UnknownFinding(m.Name, "search-unavailable");
        }

        var content = answer.Content;
        if (content is null)
            return UnknownFinding(m.Name, "no-content");

        string? json;
        try
        {
            json = await llm.CompleteAsync(
                ProductPrompt.Instructions,
                ProductPrompt.User(product, inn, formText, content),
                ct);
            Console.WriteLine(json);
        }
        catch (AiUnavailableException)
        {
            return UnknownFinding(m.Name, "llm-unavailable");
        }

        var check = ProductVerdictValidator.Validate(json, content, answer.Source, inn, product);
        if (check.Reason is { } reason)
            return UnknownFinding(m.Name, reason);

        await WriteCacheAsync(key, check.Verdict, check.Evidence, answer.Source, ct);
        return new ProductFinding(m.Name, check.Verdict, check.Evidence, answer.Source);
    }

    private ProductFinding UnknownFinding(string medName, string code)
    {
        log.LogInformation("[Product] Unknown: {Code}", code);
        return new ProductFinding(medName, ProductVerdict.Unknown, null, null);
    }

    private async Task<ProductEvidence?> ReadCacheAsync(string key, CancellationToken ct)
    {
        try
        {
            return await productCache.GetAsync(key, CacheVersions.Product, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Product cache read failed: {Type}", ex.GetType().Name);
            return null;
        }
    }

    private async Task WriteCacheAsync(
        string key, ProductVerdict verdict, string? evidence, string? source, CancellationToken ct)
    {
        try
        {
            await productCache.SetAsync(
                key,
                new ProductEvidence(verdict, evidence, source),
                CacheVersions.Product,
                DateTime.UtcNow.Add(CacheTtl),
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Product cache write failed: {Type}", ex.GetType().Name);
        }
    }

    private static string ProductKey(MedicationInput m, string product)
    {
        var normalized = Regex.Replace(product.Trim().ToLowerInvariant(), @"\s+", " ");
        return $"{ReleaseFormText.Ingredient(m).ToLowerInvariant()}|{ReleaseFormText.Form(m)}|{normalized}";
    }
}