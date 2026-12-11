using PillSync.Api.Ai.Meals;
using PillSync.Api.Models;
using Xunit;

namespace PillSync.Tests.Ai;

public class SearchMealRelationValidateTests
{
    // адрес нужен, чтобы identity подтверждалось по транслитерации вещества
    private const string Url = "https://medi.ru/instrukciya/omeprazol_21944/";

    private static MealFact Run(string relation, int offset, string evidence, string text, ReleaseFormKind form)
    {
        var json = $"{{\"relation\":\"{relation}\",\"offsetMinutes\":{offset},\"evidence\":\"{evidence}\"}}";
        return SearchMealRelationResolver.Validate(json, text, Url, "омепразол", form).Fact;
    }

    [Fact]
    public void Alternatives_before_meal_or_during_meal_are_Unknown()
    {
        var text = "Внутрь, запивая небольшим количеством воды (непосредственно перед едой или во время приема пищи). " +
                   "Капсулы обычно принимают утром. Капсулы нельзя разжевывать.";

        var fact = Run("BeforeOrAfterMeal", 0, "непосредственно перед едой или во время приема пищи",
            text, ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.Unknown, fact.Relation);
    }

    [Fact]
    public void Clear_before_meal_with_offset_is_accepted()
    {
        var fact = Run("BeforeMeal", 30, "за 30 минут до еды",
            "Таблетки принимают за 30 минут до еды.", ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.BeforeMeal, fact.Relation);
        Assert.Equal(30, fact.OffsetMinutes);
    }

    [Fact]
    public void Other_form_only_is_Unknown()
    {
        // Источник говорит о капсулах, а препарат — таблетки
        var fact = Run("BeforeMeal", 30, "за 30 минут до еды",
            "Капсулы принимают за 30 минут до еды.", ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.Unknown, fact.Relation);
    }

    [Fact]
    public void Before_or_after_with_explicit_phrase_is_accepted()
    {
        var fact = Run("BeforeOrAfterMeal", 0, "до или после еды, но не во время еды",
            "Таблетки можно принимать до или после еды, но не во время еды.", ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.BeforeOrAfterMeal, fact.Relation);
    }

    [Fact]
    public void Fasting_with_before_meal_detail_is_Unknown_for_fasting()
    {
        // Правило «натощак, за 30 минут до еды» — это BeforeMeal, а не Fasting
        var fact = Run("Fasting", 0, "натощак, за 30 минут до еды",
            "Таблетки принимают натощак, за 30 минут до еды.", ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.Unknown, fact.Relation);
    }

    [Fact]
    public void Plain_fasting_is_accepted()
    {
        var fact = Run("Fasting", 0, "натощак",
            "Таблетки принимают натощак.", ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.Fasting, fact.Relation);
    }

    [Fact]
    public void Relation_not_in_evidence_is_Unknown()
    {
        var fact = Run("BeforeMeal", 30, "во время приема пищи",
            "Таблетки принимают во время приема пищи.", ReleaseFormKind.Tablet);

        Assert.Equal(MealRelation.Unknown, fact.Relation);
    }
}