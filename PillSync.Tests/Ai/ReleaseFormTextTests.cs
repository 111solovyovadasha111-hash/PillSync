using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ReleaseFormTextTests
{
    [TestCase(ReleaseFormKind.Tablet, "таблетки")]
    [TestCase(ReleaseFormKind.Injection, "инъекционная форма")]
    [TestCase(ReleaseFormKind.Solution, "раствор; способ введения не указан")]
    [TestCase(ReleaseFormKind.Drops, "капли; способ применения не указан")]
    [TestCase(ReleaseFormKind.Inhaler, "ингаляционная форма")]
    [TestCase(ReleaseFormKind.Powder, "порошок; способ применения не указан")]
    [TestCase(ReleaseFormKind.Unknown, "форма выпуска не указана")]
    public void Description_for_each_form(ReleaseFormKind form, string expected)
        => ReleaseFormText.Description(form)
            .Should().Be(expected);

    [Test]
    public void Every_form_has_description()
        => Enum.GetValues<ReleaseFormKind>()
            .Select(ReleaseFormText.Description)
            .Should().OnlyContain(d => !string.IsNullOrWhiteSpace(d));

    [Test]
    public void Ingredient_is_trimmed()
        => ReleaseFormText.Ingredient(TestData.Med("Лосек", "  омепразол  "))
            .Should().Be("омепразол");

    [Test]
    public void Ingredient_falls_back_to_name_when_missing()
        => ReleaseFormText.Ingredient(TestData.Med("ибупрофен", null))
            .Should().Be("ибупрофен");

    [Test]
    public void Name_fallback_is_trimmed()
        => ReleaseFormText.Ingredient(TestData.Med("  ибупрофен  ", null))
            .Should().Be("ибупрофен");
}