using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class FormCheckTests
{
    [TestCase("Таблетки принимают натощак.", ReleaseFormKind.Tablet)]
    [TestCase("Таблетка покрыта оболочкой.", ReleaseFormKind.Tablet)]
    [TestCase("Раствор для инъекций, внутривенно.", ReleaseFormKind.Injection)]
    [TestCase("Ингаляции по 2 раза в день.", ReleaseFormKind.Inhaler)]
    [TestCase("Капли в нос.", ReleaseFormKind.Drops)]
    public void Own_form_word_confirms(string text, ReleaseFormKind form)
    {
        FormCheck.Confirmed(text, form)
            .Should().BeTrue();
    }

    [Test]
    public void Own_form_together_with_other_form_is_confirmed()
    {
        // если есть нужная форма, то чужие не портят
        FormCheck.Confirmed("Таблетки и капсулы принимают натощак.", ReleaseFormKind.Tablet)
            .Should().BeTrue();
    }

    [TestCase("Капсулы принимают натощак.", ReleaseFormKind.Tablet)]
    [TestCase("Раствор для инъекций.", ReleaseFormKind.Tablet)]
    [TestCase("Капли в нос.", ReleaseFormKind.Solution)]
    [TestCase("Таблетки принимают натощак.", ReleaseFormKind.Injection)]
    [TestCase("Внутривенно, медленно.", ReleaseFormKind.Tablet)]
    public void Only_other_form_is_not_confirmed(string text, ReleaseFormKind form)
    {
        FormCheck.Confirmed(text, form)
            .Should().BeFalse();
    }

    [Test]
    public void Unknown_form_always_confirms()
    {
        FormCheck.Confirmed("Капсулы принимают натощак.", ReleaseFormKind.Unknown)
            .Should().BeTrue();
    }

    [Test]
    public void No_form_mentioned_is_confirmed()
    {
        FormCheck.Confirmed("Принимают натощак.", ReleaseFormKind.Tablet)
            .Should().BeTrue();
    }

    [Test]
    public void Powder_in_nominative_case_is_another_form_for_tablet()
    {
        FormCheck.Confirmed("Порошок для приёма внутрь.", ReleaseFormKind.Tablet)
            .Should().BeFalse();
    }

    [Test]
    public void Powder_form_is_confirmed_by_its_own_word()
    {
        FormCheck.Confirmed("Порошок для приёма внутрь.", ReleaseFormKind.Powder)
            .Should().BeTrue();
    }
}