using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class MealRelationValidatorTests
{
    // адрес нужен, чтобы вещество подтверждалось по транслитерации в URL
    private const string Url = "https://medi.ru/instrukciya/omeprazol_21944/";
    private const string Ingredient = "омепразол";

    // возвращаем весь результат, чтобы проверять причину отказа, а не только Relation
    private static MealValidation Run(string relation, int offset, string evidence, string text, ReleaseFormKind form)
    {
        var json = $"{{\"relation\":\"{relation}\",\"offsetMinutes\":{offset},\"evidence\":\"{evidence}\"}}";
        return MealRelationValidator.Validate(json, text, Url, Ingredient, form);
    }

    [Test]
    public void Alternatives_before_meal_or_during_meal_are_rejected_as_mixed()
    {
        var text = "Таблетки запивают небольшим количеством воды (непосредственно перед едой или во время приема пищи). " +
                   "Капсулы нельзя разжевывать.";

        var check = Run("BeforeOrAfterMeal", 0, "непосредственно перед едой или во время приема пищи",
            text, ReleaseFormKind.Tablet);

        check.Reason.Should().Be("mixed-relations");
        check.Fact.Relation.Should().Be(MealRelation.Unknown);
    }

    [Test]
    public void Clear_before_meal_with_offset_is_accepted()
    {
        var check = Run("BeforeMeal", 30, "за 30 минут до еды",
            "Таблетки принимают за 30 минут до еды.", ReleaseFormKind.Tablet);

        check.Reason.Should().BeNull();
        check.Fact.Relation.Should().Be(MealRelation.BeforeMeal);
        check.Fact.OffsetMinutes.Should().Be(30);
    }

    [Test]
    public void Other_form_only_is_rejected()
    {
        // в инструкции описаны капсулы, препарат — таблетки
        var check = Run("BeforeMeal", 30, "за 30 минут до еды",
            "Капсулы принимают за 30 минут до еды.", ReleaseFormKind.Tablet);

        check.Reason.Should().Be("form-not-confirmed");
        check.Fact.Relation.Should().Be(MealRelation.Unknown);
    }

    [Test]
    public void Before_or_after_with_explicit_phrase_is_accepted()
    {
        var check = Run("BeforeOrAfterMeal", 0, "до или после еды, но не во время еды",
            "Таблетки можно принимать до или после еды, но не во время еды.", ReleaseFormKind.Tablet);

        check.Reason.Should().BeNull();
        check.Fact.Relation.Should().Be(MealRelation.BeforeOrAfterMeal);
    }

    [Test]
    public void Fasting_with_before_meal_detail_is_rejected()
    {
        // «натощак, за 30 минут до еды» — два разных правила, одна категория не покрывает оба
        var check = Run("Fasting", 0, "натощак, за 30 минут до еды",
            "Таблетки принимают натощак, за 30 минут до еды.", ReleaseFormKind.Tablet);

        check.Reason.Should().Be("relation-mismatch");
        check.Fact.Relation.Should().Be(MealRelation.Unknown);
    }

    [Test]
    public void Plain_fasting_is_accepted()
    {
        var check = Run("Fasting", 0, "натощак",
            "Таблетки принимают натощак.", ReleaseFormKind.Tablet);

        check.Reason.Should().BeNull();
        check.Fact.Relation.Should().Be(MealRelation.Fasting);
    }

    [Test]
    public void Relation_not_matching_evidence_is_rejected()
    {
        // модель назвала BeforeMeal, а цитата говорит о приёме во время еды
        var check = Run("BeforeMeal", 30, "во время приема пищи",
            "Таблетки принимают во время приема пищи.", ReleaseFormKind.Tablet);

        check.Reason.Should().Be("relation-mismatch");
        check.Fact.Relation.Should().Be(MealRelation.Unknown);
    }

    [Test]
    public void Evidence_not_verbatim_is_rejected()
    {
        // модель перефразировала цитату: «за полчаса» вместо «за 30 минут»
        var check = Run("BeforeMeal", 30, "за полчаса до еды",
            "Таблетки принимают за 30 минут до еды.", ReleaseFormKind.Tablet);

        check.Reason.Should().Be("evidence");
    }

    [Test]
    public void Independent_with_meal_mention_is_rejected()
    {
        var check = Run("Independent", 0, "независимо от приема пищи",
            "Таблетки можно принимать независимо от приема пищи.", ReleaseFormKind.Tablet);

        check.Reason.Should().Be("independent-with-meal");
        check.Fact.Relation.Should().Be(MealRelation.Unknown);
    }
}