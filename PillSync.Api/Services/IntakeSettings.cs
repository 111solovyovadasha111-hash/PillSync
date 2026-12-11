using PillSync.Api.Models;

namespace PillSync.Api.Services;
public record IntakeSettings( // как принимается препарат относительно еды
    FrequencyKind Frequency,
    int Interval, // X для «каждые X дней/недель/месяцев», иначе 1
    int DosesPerDay,  // 1–3, 4 = «более 3»
    MealRelation Meal,
    int OffsetMinutes = 0)
{
    public static IntakeSettings Default => new(FrequencyKind.Daily, 1, 1, MealRelation.Unknown);
}