using PillSync.Api.Ai.Dto;

namespace PillSync.Api.Ai;

public class GroundedInteractionClient(
    IYandexAiClient llm, IGroundedSearchClient search, ILogger<GroundedInteractionClient> log) : IYandexAiClient
{
    public async Task<InteractionCheckResult> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default)
    {
        var meds = request.Medications;
        var llmTask = TryLlmAsync(request, ct);  // расписание и доп. предупреждения, параллельно с поиском

        var found = new List<DrugInteraction>();
        var unresolved = new List<(string A, string B)>();

        for (var i = 0; i < meds.Count; i++)
            for (var j = i + 1; j < meds.Count; j++)
            {
                var (a, b) = (meds[i].Name, meds[j].Name);
                var ev = await search.CheckPairAsync(meds[i], meds[j], ct);
                switch (ev.Verdict)
                {
                    case PairVerdict.Contraindicated:
                        found.Add(new DrugInteraction(a, b, InteractionSeverity.Major, ev.Summary,
                            "По инструкциям сочетание противопоказано. Обсудите замену с врачом.", ev.SourceUrl));
                        break;
                    case PairVerdict.Caution:
                        found.Add(new DrugInteraction(a, b, InteractionSeverity.Moderate, ev.Summary,
                            "Принимать вместе только под контролем врача.", ev.SourceUrl));
                        break;
                    case PairVerdict.Unclear:
                        unresolved.Add((a, b));
                        break;
                        // NotFound: пара проверена, в инструкциях ничего нет
                }
            }

        var fromLlm = await llmTask;
        foreach (var li in fromLlm?.Interactions ?? []) // берется наибольшая тяжесть от ии и search
        {
            var k = found.FindIndex(f => SamePair(f, li.DrugA, li.DrugB));
            if (k < 0) found.Add(li);
            else if (li.Severity > found[k].Severity) found[k] = found[k] with { Severity = li.Severity };
        }
        unresolved.RemoveAll(u => found.Any(f => SamePair(f, u.A, u.B)));

        var schedule = fromLlm?.Schedule ?? [];

        if (meds.Count < 2)
            return new InteractionCheckResult(found, schedule)
            {
                Message = "Для проверки совместимости нужно минимум два препарата."
            };

        if (unresolved.Count > 0)
            return new InteractionCheckResult(found, schedule)
            {
                Status = CheckStatus.InsufficientData,
                Message = "Не удалось оценить пары: " +
                          string.Join("; ", unresolved.Select(u => $"{u.A} + {u.B}")) +
                          ". Это не означает, что они безопасны: проконсультируйтесь с врачом или фармацевтом."
            };

        return new InteractionCheckResult(found, schedule)
        {
            Message = found.Count == 0
                ? "В инструкциях не найдено сведений о взаимодействии между указанными препаратами. Это не гарантия безопасности."
                : "Показаны найденные сочетания. Список может быть неполным."
        };
    }

    private async Task<InteractionCheckResult?> TryLlmAsync(InteractionCheckRequest r, CancellationToken ct)
    {
        try { return await llm.CheckInteractionsAsync(r, ct); }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "LLM недоступна, продолжаем без неё");
            return null;
        }
    }

    private static bool SamePair(DrugInteraction i, string a, string b) =>
        (Eq(i.DrugA, a) && Eq(i.DrugB, b)) || (Eq(i.DrugA, b) && Eq(i.DrugB, a));

    private static bool Eq(string x, string y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
}