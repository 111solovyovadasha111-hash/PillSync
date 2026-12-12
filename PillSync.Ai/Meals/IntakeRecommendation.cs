using PillSync.Models;

namespace PillSync.Ai;

public static class IntakeRecommendation
{
    public static string For(MealRelation relation, int offsetMinutes) => relation switch
    {
        MealRelation.WithMeal => "Принимать во время еды.",
        MealRelation.BeforeMeal => $"Принимать за {offsetMinutes} мин до еды.",
        MealRelation.AfterMeal => $"Принимать через {offsetMinutes} мин после еды.",
        MealRelation.Fasting => "Принимать натощак.",
        MealRelation.Independent => "Приём пищи не влияет на приём.",
        MealRelation.BeforeOrAfterMeal => "Принимать до или после еды, но не во время.",
        _ => AiTexts.IntakeUnknown
    };
}