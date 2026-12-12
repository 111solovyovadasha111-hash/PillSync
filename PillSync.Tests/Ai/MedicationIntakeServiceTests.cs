using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Api.Services;
using PillSync.Models;
using PillSync.DTO;

namespace PillSync.Tests.Api.Services;

[TestFixture]
public class MedicationIntakeServiceTests
{
    private IMealRelationResolver _meals = null!;
    private MedicationIntakeService _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _meals = Substitute.For<IMealRelationResolver>();
        _sut = new MedicationIntakeService(_meals, NullLogger<MedicationIntakeService>.Instance);
    }

    [Test]
    public async Task Relation_set_by_user_skips_search()
    {
        var med = new Medication
        {
            Id = 1,
            Name = "Омез",
            MealRelation = MealRelation.AfterMeal,
            MealOffsetMinutes = 15
        };

        var result = await _sut.GetAsync(new[] { med });

        var item = result.Medications
            .Should().ContainSingle().Subject;

        item.FromUser
            .Should().BeTrue();

        item.MealRelation
            .Should().Be(MealRelation.AfterMeal);

        item.OffsetMinutes
            .Should().Be(15);

        item.Recommendation
            .Should().Be("Принимать через 15 мин после еды.");

        _meals.ReceivedCalls()
            .Should().BeEmpty();
    }

    [Test]
    public async Task Failed_lookup_for_one_medication_does_not_break_others()
    {
        var failing = new Medication { Id = 1, Name = "Фуфломицин", ActiveIngredient = "фуфломицин" };
        var ok = new Medication { Id = 2, Name = "Омепразол", ActiveIngredient = "омепразол" };

        _meals.ResolveAsync(Arg.Is<MedicationInput>(
            m => m.Name == "Фуфломицин"), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<MealFact>(
                new AiUnavailableException("Сервис поиска недоступен")));

        _meals.ResolveAsync(Arg.Is<MedicationInput>(
            m => m.Name == "Омепразол"), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new MealFact(
                Relation: MealRelation.BeforeMeal, OffsetMinutes: 30, SourceUrl: "https://medi.ru/x")));

        var result = await _sut.GetAsync(new[] { failing, ok });

        result.Medications
            .Should().HaveCount(2);

        result.Medications[0].MealRelation
            .Should().Be(MealRelation.Unknown);

        result.Medications[0].Recommendation
            .Should().Be(AiTexts.IntakeLookupFailed);

        result.Medications[1].MealRelation
            .Should().Be(MealRelation.BeforeMeal);
    }
}