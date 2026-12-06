using Microsoft.VisualBasic;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Models;
using PillSync.Api.Services;

namespace PillSync.Api.Ai;

public sealed class GroundedInteractionClient(
    IGroundedSearchClient search,
    ILogger<GroundedInteractionClient> log) : IYandexAiClient
{
    public async Task<InteractionsResponse> CheckInteractionsAsync(
        InteractionCheckRequest request, CancellationToken ct = default)
    {
        var raw = request.Medications;

        if (raw.Count < 2)
        {
            return new InteractionsResponse(
                CheckStatus.InsufficientData,
                [],
               "Для проверки совместимости нужно минимум два препарата."
            );
        }

        // Правило приёма: только если пользователь его не знает
        var meds = new List<MedicationInput>();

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

        var status = unresolved.Count > 0 ? CheckStatus.InsufficientData : CheckStatus.Completed;
        var message = status == CheckStatus.InsufficientData
            ? "Недостаточно данных для оценки совместимости. Проконсультируйтесь с врачом или фармацевтом."
            : null;

        return new InteractionsResponse(status, found, message);
    }
}