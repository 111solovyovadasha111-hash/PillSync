using PillSync.Api.Ai.Dto;
using PillSync.Api.Models;
using PillSync.Api.Services;

namespace PillSync.Api.Ai;

public class GroundedInteractionClient(
    IGroundedSearchClient search, IMealRelationResolver meals,
    ILogger<GroundedInteractionClient> log) : IYandexAiClient
{
    public async Task<InteractionCheckResult> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default)
    {
        var raw = request.Medications;

        if (raw.Count < 2)
        {
            var single = IntakePlanner.Build(raw, []);
            return new InteractionCheckResult([], ToItems(single))
            {
                Status = CheckStatus.InsufficientData,
                Message = "Для проверки совместимости нужно минимум два препарата."
            };
        }

        // Правило приёма: только если пользователь его не знает
        var meds = new List<MedicationInput>();
        foreach (var m in raw) meds.Add(await WithResolvedMealAsync(m, ct));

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
                }
            }

        var plan = IntakePlanner.Build(meds, found);

        var (status, main) = unresolved.Count > 0
            ? (CheckStatus.InsufficientData,
               "Не удалось оценить пары: " + string.Join("; ", unresolved.Select(u => $"{u.A} + {u.B}")) +
               ". Это не означает, что они безопасны: проконсультируйтесь с врачом или фармацевтом.")
            : (CheckStatus.Completed, found.Count == 0
               ? "В инструкциях не найдено сведений о взаимодействии между указанными препаратами. Это не гарантия безопасности."
               : "Показаны найденные сочетания. Список может быть неполным.");

        var notes = new List<string> { main };
        if (!plan.AllConstraintsMet)
            notes.Add("Не все приёмы удалось развести по времени так, как требуют взаимодействия: " +
                      "уточните расписание у врача или фармацевта.");

        return new InteractionCheckResult(found, ToItems(plan))
        {
            Status = status,
            Message = string.Join(" ", notes)
        };
    }

    private async Task<MedicationInput> WithResolvedMealAsync(MedicationInput m, CancellationToken ct)
    {
        var s = m.Intake ?? IntakeSettings.Default;
        if (s.Frequency == FrequencyKind.AsNeeded || s.Meal != MealRelation.Unknown)
            return m;

        try
        {
            var fact = await meals.ResolveAsync(m, ct);
            return m with { Intake = s with { Meal = fact.Relation, OffsetMinutes = fact.OffsetMinutes } };
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            log.LogWarning(ex, "Не удалось узнать правило приёма относительно еды для {Name}", m.Name);
            return m;   // останется Unknown
        }
    }

    private static List<IntakeScheduleItem> ToItems(IntakePlanner.Plan plan) =>
        plan.Doses.Select(d => new IntakeScheduleItem(d.Medication, d.Time, d.Instruction))
            .Concat(plan.AsNeeded.Select(n =>
                new IntakeScheduleItem(n, "по необходимости", "принимать только по необходимости")))
            .ToList();

    private static List<IntakeScheduleItem> ToItems(IReadOnlyList<MedicationInput> meds) =>
        ToItems(IntakePlanner.Build(meds, []));
}