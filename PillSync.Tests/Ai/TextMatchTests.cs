namespace PillSync.Tests.Ai;
using PillSync.Api.Ai;
public class TextMatchTests
{
    [Fact]
    public void Normalize_ignores_case_and_yo()
    {
        var result = TextMatch.Normalize("ПРИЁМ Пищи");
        Assert.Equal("прием пищи", result);
    }
    
   [Fact]
    public void Normalize_removes_markdown_and_citations()
    {
        var result = TextMatch.Normalize("**До или после приёма** [1][3].");
        Assert.DoesNotContain("[", result);
        Assert.DoesNotContain("**", result);
        Assert.Equal("до или после приема.", result);
    }

    // TextMatch.Stem берёт первые 5 букв
    [Fact]
    public void Stem_takes_first_five_letters()
        => Assert.Equal("омепр", TextMatch.Stem("омепразол"));

    [Fact]
    public void Identity_by_ingredient_in_text()
        => Assert.True(TextMatch.IdentityConfirmed(
            "Омепразол — ингибитор протонной помпы.", null, "омепразол"));

    [Fact]
    public void Identity_by_latin_name_in_url()
        => Assert.True(TextMatch.IdentityConfirmed(
            "Текст без названия.", "https://medi.ru/instrukciya/omeprazol_21948/", "омепразол"));

    [Fact]
    public void Identity_for_multiword_ingredient_uses_first_word()
        => Assert.True(TextMatch.IdentityConfirmed(
            "Левотироксин применяют при гипотиреозе.", null, "левотироксин натрия"));

    [Fact]
    public void Other_drug_is_not_identity()
        => Assert.False(TextMatch.IdentityConfirmed(
            "Фосфомицин: принимать натощак.",
            "https://medi.ru/instrukciya/fosfomicin-lekt_16658/", "фуфломицин"));

    [Fact]
    public void Moclobemide_is_not_confirmed_by_klomipramine_page()
        => Assert.False(TextMatch.IdentityConfirmed(
            "Кломипрамин применяют при депрессии.",
            "https://medi.ru/instrukciya/klomipramin_20545/", "моклобемид"));

    [Fact]
    public void Empty_text_and_no_url_is_not_identity()
        => Assert.False(TextMatch.IdentityConfirmed("", null, "омепразол"));
}