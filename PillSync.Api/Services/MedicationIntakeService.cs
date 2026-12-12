using PillSync.Ai;
using PillSync.Api.Mapping;
using PillSync.Models;

namespace PillSync.Api.Services;

public sealed class MedicationIntakeService(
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
            return med.ToIntakeInfo(fact.Relation, fact.OffsetMinutes,
                fact.SourceUrl, fromUser: false);
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "Meal rule lookup failed for medication {MedicationId}", med.Id);
            return med.ToIntakeInfo(MealRelation.Unknown, 0, sourceUrl: null, fromUser: false,
                recommendation: AiTexts.IntakeLookupFailed);
        }
    }
}