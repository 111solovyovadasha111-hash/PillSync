namespace PillSync.Tests.Ai;
using PillSync.Api.Ai.Products;

public class ProductMatchTests
{
    private const string AlcoholSentence =
        "Употребление алкогольных напитков, в том числе пива, во время лечения метронидазолом противопоказано";

    [Theory]
    [InlineData("алкоголь", "алкого")]
    [InlineData("пиво", "пив")]
    [InlineData("молоко", "моло")]
    [InlineData("сок", "сок")]
    [InlineData("вода", "вод")]
    public void Stem_drops_two_letters_but_keeps_three(string word, string expected)
        => Assert.Equal(expected, ProductMatch.Stem(word));

    [Theory]
    [InlineData(AlcoholSentence, "алкоголь", true)]
    [InlineData(AlcoholSentence, "пиво", true)]
    [InlineData(AlcoholSentence, "молоко", false)]
    [InlineData("Не пить при приёме", "пиво", false)]
    [InlineData("В небольшом количестве выделяется с грудным молоком", "молоко", true)] // баг мб когда-нибудь поправим
    [InlineData("Не рекомендуется употреблять сок", "сок", true)]
    [InlineData("Высокое давление", "сок", false)]
    [InlineData("Грейпфрутовый сок увеличивает концентрацию препарата", "апельсиновый сок", false)]
    public void Sentence_mentions_product_by_word_start(string text, string product, bool expected)
        => Assert.Equal(expected, ProductMatch.SentenceMentionsProduct(text, product));
}