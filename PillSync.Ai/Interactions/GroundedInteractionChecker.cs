using Microsoft.Extensions.Logging;
using PillSync.Ai.Dto;
using PillSync.DTO;

namespace PillSync.Ai;

public class GroundedInteractionChecker(
    IPairInteractionChecker interactionChecker,
    ILogger<GroundedInteractionChecker> log) : IInteractionChecker
{
    public async Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default)
    {
        var meds = request.Medications;

        if (meds.Count < 2)
        {
            return new InteractionsResponse(
                CheckStatus.InsufficientData,
                [],
               "Для проверки совместимости нужно минимум два препарата."
            );
        }

        var found = new List<DrugInteraction>();
        var unresolved = new List<(string A, string B)>();

        for (var i = 0; i < meds.Count; i++)
            for (var j = i + 1; j < meds.Count; j++)
            {
                var (a, b) = (meds[i].Name, meds[j].Name);
                var ev = await interactionChecker.CheckAsync(meds[i], meds[j], ct);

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

        var pairCount = meds.Count * (meds.Count - 1) / 2;
        var unclearCount = unresolved.Count;
        var status = unresolved.Count > 0 ? CheckStatus.InsufficientData : CheckStatus.Completed;

        log.LogInformation("[Interactions] Status: {Status}, pairs: {Pairs}, unclear: {Unclear}",
        status, pairCount, unclearCount);

        var message = status == CheckStatus.InsufficientData
            ? "Недостаточно данных для оценки совместимости. Проконсультируйтесь с врачом или фармацевтом."
            : null;

        return new InteractionsResponse(status, found, message);
    }
}