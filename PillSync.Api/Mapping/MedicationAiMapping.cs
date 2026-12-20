using PillSync.Ai;
using PillSync.Models;
using PillSync.DTO;

namespace PillSync.Api.Mapping;

public static class MedicationAiMapping
{
    public static MedicationInput ToAiInput(this Medication m) =>
        new(
            Name: m.Name,
            ActiveIngredient: m.ActiveIngredient,
            Dose: m.Dose,
            DoseUnit: m.DoseUnit,
            Intake: new IntakeSettings(
                Frequency: m.Frequency,
                Interval: m.Interval,
                DosesPerDay: m.DosesPerDay,
                Meal: m.MealRelation,
                OffsetMinutes: m.MealOffsetMinutes
            ),
            ReleaseForm: m.ReleaseForm
        );

    public static MedicationIntakeInfo ToIntakeInfo(
       this Medication m,
       MealRelation relation,
       int offset,
       string? sourceUrl,
       bool fromUser,
       string? recommendation = null,
       string? evidence = null) =>
       new(m.Id, m.Name, relation, offset, sourceUrl, fromUser,
           recommendation ?? IntakeRecommendation.For(relation, offset),
           evidence);
}