using System.Text.Json.Serialization;

namespace PillSync.Models;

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