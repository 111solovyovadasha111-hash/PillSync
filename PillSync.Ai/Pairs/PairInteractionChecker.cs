using Microsoft.Extensions.Logging;
using PillSync.DTO;

namespace PillSync.Ai;

public class PairInteractionChecker(
    ISearchApiClient search,
    IPairInteractionCache cache,
    ILogger<PairInteractionChecker> log) : IPairInteractionChecker
{
    public async Task<PairEvidence> CheckAsync(
        MedicationInput a, MedicationInput b, CancellationToken ct = default)
    {
        var key = PairKey(a, b);

        try
        {
            var cached = await cache.GetAsync(key, CacheVersions.Pair, ct);
            if (cached is not null) return cached;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Pair cache read failed: {Type}", ex.GetType().Name);
        }

        var result = await AskPairAsync(a, b, ct);


        if (result.Verdict != PairVerdict.Unclear)
        {
            var days = result.Verdict is PairVerdict.Contraindicated or PairVerdict.Caution ? 30 : 7;
            try
            {
                await cache.SetAsync(key, result, CacheVersions.Pair, DateTime.UtcNow.AddDays(days), ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogWarning("Pair cache write failed: {Type}", ex.GetType().Name);
            }
        }
        return result;
    }

    private async Task<PairEvidence> AskPairAsync(MedicationInput a, MedicationInput b, CancellationToken ct)
    {
        SearchAnswer answer;
        try
        {
            answer = await search.AskAsync(Question(a, b), ct);
            Console.WriteLine(answer);
        }
        catch (AiUnavailableException)
        {
            log.LogInformation("[Pair] Unclear: search-unavailable");
            return new PairEvidence(PairVerdict.Unclear, "Сервис поиска не ответил.", null);
        }

        if (answer.Content is null)
        {
            log.LogInformation("[Pair] Unclear: no-content");
            return new PairEvidence(PairVerdict.Unclear, "Пустой ответ сервиса.", null);
        }
        var ingA = ReleaseFormText.Ingredient(a);
        var ingB = ReleaseFormText.Ingredient(b);
        if (!TextMatch.IdentityConfirmed(answer.Content, answer.Source, ingA) ||
            !TextMatch.IdentityConfirmed(answer.Content, answer.Source, ingB))
        {
            log.LogInformation("[Pair] Unclear: identity");
            return new PairEvidence(PairVerdict.Unclear, "Источник не подтверждает оба препарата.", null);
        }

        var (verdict, summary) = SearchAnswerParser.Classify(answer.Content);
        Console.WriteLine(summary);
        if (verdict == PairVerdict.Unclear)
            log.LogInformation("[Pair] Unclear: unsure");

        return new PairEvidence(verdict, summary, answer.Source);
    }
    /// <summary>
    /// вопрос для SearchApi
    /// </summary>
    private static string Question(MedicationInput a, MedicationInput b)
    {
        var nameA = ReleaseFormText.Ingredient(a);
        var nameB = ReleaseFormText.Ingredient(b);
        var formA = ReleaseFormText.Description(a.ReleaseForm);
        var formB = ReleaseFormText.Description(b.ReleaseForm);

        return
            $"Есть ли клинически значимое взаимодействие между препаратом {nameA} (форма выпуска: {formA}) " +
            $"и препаратом {nameB} (форма выпуска: {formB})? " +
            "Оцени именно указанные формы. Не переноси ограничения для других форм или способов введения. " +
            "Начни ответ со слова «Да» или «Нет», затем кратко опиши риск. " +
            "Укажи, противопоказано сочетание или требует осторожности. " +
            "Если для этих форм данных недостаточно, так и напиши.";
    }
    /// <summary>
    /// ключ-пара для кэша: ингр1|форма1|ингр2|форма2,
    /// </summary>
    private static string PairKey(MedicationInput a, MedicationInput b)
    {
        var first = $"{ReleaseFormText.Ingredient(a).ToLowerInvariant()}|{ReleaseFormText.Form(a)}";
        var second = $"{ReleaseFormText.Ingredient(b).ToLowerInvariant()}|{ReleaseFormText.Form(b)}";
        if (string.CompareOrdinal(first, second) > 0)
            (first, second) = (second, first);
        return $"{first}|{second}";
    }
}