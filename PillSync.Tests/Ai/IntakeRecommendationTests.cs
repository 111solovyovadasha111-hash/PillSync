using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class IntakeRecommendationTests
{
    [TestCase(MealRelation.WithMeal, 0, "Принимать во время еды.")]
    [TestCase(MealRelation.BeforeMeal, 30, "Принимать за 30 мин до еды.")]
    [TestCase(MealRelation.AfterMeal, 15, "Принимать через 15 мин после еды.")]
    [TestCase(MealRelation.Fasting, 0, "Принимать натощак.")]
    [TestCase(MealRelation.Independent, 0, "Приём пищи не влияет на приём.")]
    [TestCase(MealRelation.BeforeOrAfterMeal, 0, "Принимать до или после еды, но не во время.")]
    public void Text_for_known_relation(MealRelation relation, int offset, string expected)
        => IntakeRecommendation.For(relation, offset)
        .Should().Be(expected);

    [Test]
    public void Unknown_relation_gives_fallback_text()
        => IntakeRecommendation.For(MealRelation.Unknown, 0)
        .Should().Be(AiTexts.IntakeUnknown);
}