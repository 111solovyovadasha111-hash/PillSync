using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;

namespace PillSync.Tests.Ai;

[TestFixture]
public class AiJsonTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Empty_input_gives_empty_reason(string? raw)
    {
        using var doc = AiJson.ReadObject(raw, out var reason);

        doc.Should().BeNull();
        reason.Should().Be("empty");
    }

    [Test]
    public void Text_around_json_is_ignored()
    {
        const string raw = "Вот ответ: {\"verdict\":\"Allowed\"} Спасибо за вопрос.";

        using var doc = AiJson.ReadObject(raw, out var reason);

        reason.Should().BeNull();
        doc.Should().NotBeNull();
        doc!.RootElement.GetProperty("verdict").GetString()
            .Should().Be("Allowed");
    }

    [TestCase("Ответ без скобок.")]
    [TestCase("[1,2,3]")]
    public void Text_without_object_gives_no_json(string raw)
    {
        using var doc = AiJson.ReadObject(raw, out var reason);

        doc.Should().BeNull();
        reason.Should().Be("no-json");
    }

    [Test]
    public void Closing_brace_before_opening_gives_no_json()
    {
        using var doc = AiJson.ReadObject("} текст {", out var reason);

        doc.Should().BeNull();
        reason.Should().Be("no-json");
    }

    [Test]
    public void Broken_json_gives_parse_reason()
    {
        using var doc = AiJson.ReadObject("{ verdict: Allowed }", out var reason);

        doc.Should().BeNull();
        reason.Should().Be("parse");
    }

    [Test]
    public void Array_with_one_object_is_read_as_that_object()
    {
        // подстрока от первой «{ » до последней « } » совпадает с объектом внутри массива
        using var doc = AiJson.ReadObject("[{\"verdict\":\"Allowed\"}]", out var reason);

        reason.Should().BeNull();
        doc!.RootElement.GetProperty("verdict").GetString()
            .Should().Be("Allowed");
    }

    [Test]
    public void Array_with_two_objects_is_rejected_as_parse()
    {
        // две части подряд — не один документ
        using var doc = AiJson.ReadObject("[{\"a\":1},{\"a\":2}]", out var reason);

        doc.Should().BeNull();
        reason.Should().Be("parse");
    }

    [Test]
    public void GetString_returns_null_for_non_string_field()
    {
        using var doc = AiJson.ReadObject("{\"verdict\":1}", out _);

        AiJson.GetString(doc!.RootElement, "verdict")
            .Should().BeNull();
    }

    [Test]
    public void GetString_returns_null_for_missing_field()
    {
        using var doc = AiJson.ReadObject("{\"verdict\":\"Allowed\"}", out _);

        AiJson.GetString(doc!.RootElement, "evidence")
            .Should().BeNull();
    }
}