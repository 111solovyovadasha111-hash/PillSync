using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;

namespace PillSync.Tests.Ai;

[TestFixture]
public class TextMatchTests
{
    [Test]
    public void Normalize_ignores_case_and_yo()
        => TextMatch.Normalize("ПРИЁМ Пищи").Should().Be("прием пищи");

    [Test]
    public void Normalize_removes_markdown_and_citations()
    {
        var result = TextMatch.Normalize("**До или после приёма** [1][3].");

        result.Should().NotContain("[");
        result.Should().NotContain("**");
        result.Should().Be("до или после приема.");
    }

    [Test]
    public void Identity_by_ingredient_in_text()
        => TextMatch.IdentityConfirmed(
                "Омепразол — ингибитор протонной помпы.", null, "омепразол")
            .Should().BeTrue();

    [Test]
    public void Identity_by_latin_name_in_url()
        => TextMatch.IdentityConfirmed(
                "Текст без названия.", "https://medi.ru/instrukciya/omeprazol_21948/", "омепразол")
            .Should().BeTrue();

    [Test]
    public void Identity_for_multiword_ingredient_uses_first_word()
        => TextMatch.IdentityConfirmed(
                "Левотироксин применяют при гипотиреозе.", null, "левотироксин натрия")
            .Should().BeTrue();

    [Test]
    public void Other_drug_is_not_identity()
        => TextMatch.IdentityConfirmed(
                "Фосфомицин: принимать натощак.",
                "https://medi.ru/instrukciya/fosfomicin-lekt_16658/", "фуфломицин")
            .Should().BeFalse();

    [Test]
    public void Moclobemide_is_not_confirmed_by_klomipramine_page()
        => TextMatch.IdentityConfirmed(
                "Кломипрамин применяют при депрессии.",
                "https://medi.ru/instrukciya/klomipramin_20545/", "моклобемид")
            .Should().BeFalse();

    [Test]
    public void Empty_text_and_no_url_is_not_identity()
        => TextMatch.IdentityConfirmed("", null, "омепразол")
            .Should().BeFalse();
}