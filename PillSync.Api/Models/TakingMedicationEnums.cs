namespace PillSync.Api.Models;

public enum FrequencyKind
{
    Daily,
    EveryNDays,
    EveryNWeeks,
    EveryNMonths,
    AsNeeded
}

public enum MealRelation
{
    Unknown,
    Independent,
    WithMeal,
    BeforeMeal,
    AfterMeal,
    Fasting,
    BeforeOrAfterMeal
}