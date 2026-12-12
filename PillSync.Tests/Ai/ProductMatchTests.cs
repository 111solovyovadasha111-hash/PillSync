using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ProductMatchTests
{
    private const string AlcoholSentence =
        "Употребление алкогольных напитков, в том числе пива, во время лечения метронидазолом противопоказано";

    [TestCase("алкоголь", "алкого")]
    [TestCase("пиво", "пив")]
    [TestCase("молоко", "моло")]
    [TestCase("сок", "сок")]
    [TestCase("вода", "вод")]
    public void Stem_drops_two_letters_but_keeps_three(string word, string expected)
        => ProductMatch.Stem(word).Should().Be(expected);

    [TestCase(AlcoholSentence, "алкоголь", true)]
    [TestCase(AlcoholSentence, "пиво", true)]
    [TestCase(AlcoholSentence, "молоко", false)]
    [TestCase("Не пить при приёме", "пиво", false)]
    [TestCase("В небольшом количестве выделяется с грудным молоком", "молоко", true)] // баг мб когда-нибудь поправим
    [TestCase("Не рекомендуется употреблять сок", "сок", true)]
    [TestCase("Высокое давление", "сок", false)]
    [TestCase("Грейпфрутовый сок увеличивает концентрацию препарата", "апельсиновый сок", false)]
    public void Sentence_mentions_product_by_word_start(string text, string product, bool expected)
        => ProductMatch.SentenceMentionsProduct(text, product).Should().Be(expected);
}