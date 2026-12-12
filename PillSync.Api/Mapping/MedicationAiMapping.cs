using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Api.Mapping;

public static class MedicationAiMapping
{
    public static MedicationInput ToAiInput(this Medication m) =>
        new(m.Name, m.ActiveIngredient, m.ReleaseForm);

    public static MedicationIntakeInfo ToIntakeInfo(this Medication m, MealRelation relation,
        int offset, string? sourceUrl, bool fromUser, string? recommendation = null) =>
        new(m.Id, m.Name, relation, offset, sourceUrl, fromUser,
            recommendation ?? IntakeRecommendation.For(relation, offset));
}