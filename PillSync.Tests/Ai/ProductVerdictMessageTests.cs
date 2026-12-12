using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ProductVerdictMessageTests
{
    [TestCase(ProductVerdict.Forbidden, "противопоказано")]
    [TestCase(ProductVerdict.Limited, "ограничения")]
    [TestCase(ProductVerdict.Allowed, "разрешено")]
    [TestCase(ProductVerdict.Unknown, "Не удалось подтвердить")]
    public void Message_contains_key_phrase(ProductVerdict verdict, string phrase)
        => ProductVerdictMessage.For(verdict).Should().Contain(phrase);

    [Test]
    public void Every_verdict_has_non_empty_message()
        => Enum.GetValues<ProductVerdict>()
            .Select(ProductVerdictMessage.For)
            .Should().OnlyContain(m => !string.IsNullOrWhiteSpace(m));
}