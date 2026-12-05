using System.Text.Json.Serialization;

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

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProductVerdict
{ 
    Unknown = 0,
    Allowed = 1, 
    Limited = 2, 
    Forbidden = 3
}