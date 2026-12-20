using PillSync.Ai;
using PillSync.Api.Mapping;
using PillSync.Models;

namespace PillSync.Api.Services;

public class MedicationIntakeService(
    IMealRelationResolver meals,
    ILogger<MedicationIntakeService> log) : IMedicationIntakeService
{
    public async Task<MedicationsIntakeResponse> GetAsync(IReadOnlyList<Medication> meds,
        CancellationToken ct = default)
    {
        var items = new List<MedicationIntakeInfo>(meds.Count);
        foreach (var med in meds)
            items.Add(await ResolveOneAsync(med, ct));
        return new MedicationsIntakeResponse(items);
    }

    private async Task<MedicationIntakeInfo> ResolveOneAsync(Medication med, CancellationToken ct)
    {
        // если правило задано пользователем, то поиск не запускаем
        if (med.MealRelation != MealRelation.Unknown)
            return med.ToIntakeInfo(med.MealRelation, med.MealOffsetMinutes,
                sourceUrl: null, fromUser: true);

        try
        {
            var fact = await meals.ResolveAsync(med.ToAiInput(), ct);
            return med.ToIntakeInfo(
                fact.Relation,
                fact.OffsetMinutes,
                sourceUrl: fact.SourceUrl,
                fromUser: false,
                recommendation: BuildRecommendation(fact),
                evidence: ShortenQuote(fact.Evidence));
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "Meal rule lookup failed for medication {MedicationId}", med.Id);
            return med.ToIntakeInfo(MealRelation.Unknown, 0,
                sourceUrl: null,
                fromUser: false,
                recommendation: AiTexts.IntakeLookupFailed);
        }
    }

    private static string BuildRecommendation(MealFact fact) => fact.Relation switch
    {
        MealRelation.Fasting => "Принимать натощак.",
        MealRelation.WithMeal => "Принимать во время еды.",
        MealRelation.BeforeMeal => $"Принимать за {fact.OffsetMinutes} мин до еды.",
        MealRelation.AfterMeal => $"Принимать через {fact.OffsetMinutes} мин после еды.",
        MealRelation.BeforeOrAfterMeal => "Можно принимать до или после еды.",
        MealRelation.Independent => "Приём пищи не влияет на приём препарата.",
        _ when fact.Evidence is not null =>
            "В инструкции указано несколько вариантов приёма относительно еды. Уточните у фармацевта, как принимать препарат.",
        _ => AiTexts.IntakeUnknown
    };

    private static string? ShortenQuote(string? quote, int max = 300)
    {
        if (string.IsNullOrWhiteSpace(quote)) return null;
        var text = quote.Trim();
        if (text.Length <= max) return text;
        int cut = text.LastIndexOf(' ', max);
        return (cut > 0 ? text[..cut] : text[..max]) + "…";
    }
}