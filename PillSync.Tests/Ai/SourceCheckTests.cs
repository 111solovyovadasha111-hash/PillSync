using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;

namespace PillSync.Tests.Ai;

[TestFixture]
public class SourceCheckTests
{
    private const string Source = "Таблетки принимают натощак, за 30 минут до еды.";

    [Test]
    public void Exact_quote_passes()
    {
        SourceCheck.IsVerbatim("принимают натощак, за 30 минут до еды", Source).Should().BeTrue();
    }

    [Test]
    public void Paraphrase_fails()
    {
        // тот же смысл, но не дословно
        SourceCheck.IsVerbatim("принимают натощак примерно за полчаса до еды", Source)
            .Should().BeFalse();
    }

    [Test]
    public void Quote_shorter_than_five_chars_fails_even_if_it_is_in_text()
    {
        // короче 5 символов
        SourceCheck.IsVerbatim("нато", Source)
            .Should().BeFalse();
    }

    [Test]
    public void Quote_of_exactly_five_chars_passes()
    {
        SourceCheck.IsVerbatim("натощ", Source)
            .Should().BeTrue();
    }

    [TestCase("НАТОЩАК")]
    [TestCase("Натощак")]
    public void Case_is_ignored(string quote)
    {
        SourceCheck.IsVerbatim(quote, Source)
            .Should().BeTrue();
    }

    [Test]
    public void Yo_and_ye_are_treated_as_equal_in_quote()
    {
        const string text = "Таблетки принимают всё натощак.";

        SourceCheck.IsVerbatim("все натощак", text)
            .Should().BeTrue();
    }

    [Test]
    public void Yo_and_ye_are_treated_as_equal_in_source()
    {
        const string text = "Таблетки принимают все натощак.";

        SourceCheck.IsVerbatim("всё натощак", text)
            .Should().BeTrue();
    }

    [Test]
    public void Spaces_around_quote_are_trimmed()
    {
        SourceCheck.IsVerbatim("  натощак  ", Source)
            .Should().BeTrue();
    }

    [Test]
    public void Extra_spaces_in_source_are_collapsed()
    {
        const string text = "Принимают за 30    минут до еды.";

        SourceCheck.IsVerbatim("за 30 минут до еды", text)
            .Should().BeTrue();
    }

    [Test]
    public void Markdown_and_citations_in_source_are_ignored()
    {
        const string text = "Таблетки **принимают натощак** [1].";

        SourceCheck.IsVerbatim("принимают натощак", text)
            .Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Empty_evidence_fails(string? evidence)
    {
        SourceCheck.IsVerbatim(evidence, Source)
            .Should().BeFalse();
    }

    [Test]
    public void Longer_quote_than_source_fails()
    {
        // цитата не может быть шире источника
        SourceCheck.IsVerbatim("Таблетки принимают натощак, за 30 минут до еды и с водой", Source)
            .Should().BeFalse();
    }
}