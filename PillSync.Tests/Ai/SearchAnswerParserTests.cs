using PillSync.Api.Ai.Pairs;
using Xunit;

namespace PillSync.Tests.Ai;

public class SearchAnswerParserTests
{
    [Theory]
    // Противопоказано
    [InlineData("**Да**, сочетание **противопоказано**: риск кровотечения.", PairVerdict.Contraindicated)]
    [InlineData("Да, сочетание противопоказано.", PairVerdict.Contraindicated)]
    [InlineData("**Противопоказано**: риск миопатии и рабдомиолиза.", PairVerdict.Contraindicated)]
    [InlineData("**Да**, сочетание **противопоказано**: снижение сократимости миокарда, гипотензия, AV-блокада.", PairVerdict.Contraindicated)]

    // Осторожность
    [InlineData("**Да**, необходимо снизить дозу азатиоприна до **четверти** от обычной.", PairVerdict.Caution)]
    [InlineData("**Да**, требуется осторожность и контроль давления.", PairVerdict.Caution)]
    [InlineData("**Да**, требуется контроль.[1]", PairVerdict.Caution)]
    [InlineData("Да.", PairVerdict.Caution)]

    // Не найдено
    [InlineData("Ничего не найдено.", PairVerdict.NotFound)]
    [InlineData("Ничего не найдено.[1][3]", PairVerdict.NotFound)]
    [InlineData("**Нет**, взаимодействий не выявлено.", PairVerdict.NotFound)]

    // Не найдено, но описан серьёзный риск: не чистый результат
    [InlineData("**Не найдено**, но возможны **кровотечения**.", PairVerdict.Unclear)]
    [InlineData("**Взаимодействие не найдено.** Описаны **судороги** и **серотониновый синдром**.", PairVerdict.Unclear)]
    [InlineData("Ничего не найдено. Описаны судороги при передозировке.", PairVerdict.Unclear)]

    // Неясно
    [InlineData("**Нет однозначного ответа** на этот вопрос.", PairVerdict.Unclear)]
    [InlineData("**Нет однозначного ответа**. Линезолид нельзя сочетать с ИОЗС.", PairVerdict.Unclear)]
    [InlineData("Не удалось получить надёжный ответ.", PairVerdict.Unclear)]
    [InlineData("Нет данных о взаимодействии.", PairVerdict.Unclear)]
    [InlineData("Нет информации о взаимодействии.", PairVerdict.Unclear)]
    [InlineData("Просто текст без формы.", PairVerdict.Unclear)]
    public void Verdict_from_answer_text(string raw, PairVerdict expected)
    {
        var (verdict, _) = SearchAnswerParser.Classify(raw);

        Assert.Equal(expected, verdict);
    }

    [Theory]
    [InlineData("Не противопоказано при указанных дозах.")]
    [InlineData("**Не противопоказано** одновременное применение.")]
    public void Not_contraindicated_is_not_read_as_contraindicated(string raw)
    {
        var (verdict, _) = SearchAnswerParser.Classify(raw);

        Assert.NotEqual(PairVerdict.Contraindicated, verdict);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_answer_is_Unclear(string? raw)
    {
        var (verdict, _) = SearchAnswerParser.Classify(raw);

        Assert.Equal(PairVerdict.Unclear, verdict);
    }

    [Fact]
    public void Summary_drops_citations_markup_and_disclaimer()
    {
        var raw = "**Нет**, взаимодействий не найдено.[1][3] " +
                  "Перед приёмом препаратов проконсультироваться с врачом.";

        var (_, summary) = SearchAnswerParser.Classify(raw);

        Assert.DoesNotContain("[1]", summary);
        Assert.DoesNotContain("**", summary);
        Assert.DoesNotContain("проконсультироваться", summary);
        Assert.Contains("взаимодействий не найдено", summary);
    }

    [Fact]
    public void Summary_is_truncated()
    {
        var raw = "**Да**, " + new string('о', 1000) + ".";

        var (_, summary) = SearchAnswerParser.Classify(raw);

        Assert.True(summary.Length <= 401);
    }
}