using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ProductInputRulesTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase("а")] // меньше 2 символов
    [TestCase("<script>")] // недопустимые знаки
    [TestCase("молоко 3,2%")]  //  % не разрешён
    public void Invalid_input_is_rejected(string? raw)
        => ProductInputRules.Normalize(raw).Should().BeNull();

    [Test]
    public void Input_of_101_chars_is_rejected()
        => ProductInputRules.Normalize(new string('а', 101))
        .Should().BeNull();

    [Test]
    public void Input_of_100_chars_is_accepted()
        => ProductInputRules.Normalize(new string('а', 100))
        .Should().HaveLength(100);

    [TestCase("  алкоголь  ", "алкоголь")]
    [TestCase("грейпфрутовый сок", "грейпфрутовый сок")]
    [TestCase("кефир (2 шт.)", "кефир (2 шт.)")]
    public void Valid_input_is_trimmed_and_kept(string raw, string expected)
        => ProductInputRules.Normalize(raw)
        .Should().Be(expected);
}