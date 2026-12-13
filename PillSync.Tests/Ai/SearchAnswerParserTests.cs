using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;

namespace PillSync.Tests.Ai;

[TestFixture]
public class SearchAnswerParserTests
{
    [TestCase("**Да**, сочетание **противопоказано**: риск кровотечения.", PairVerdict.Contraindicated)]
    [TestCase("Да, сочетание противопоказано.", PairVerdict.Contraindicated)]
    [TestCase("**Противопоказано**: риск миопатии и рабдомиолиза.", PairVerdict.Contraindicated)]
    [TestCase("**Да**, сочетание **противопоказано**: снижение сократимости миокарда, гипотензия, AV-блокада.", PairVerdict.Contraindicated)]
    
    // осторожность
    [TestCase("**Да**, необходимо снизить дозу азатиоприна до **четверти** от обычной.", PairVerdict.Caution)]
    [TestCase("**Да**, требуется осторожность и контроль давления.", PairVerdict.Caution)]
    [TestCase("**Да**, требуется контроль.[1]", PairVerdict.Caution)]
    [TestCase("Да.", PairVerdict.Caution)]
    
    // не найдено
    [TestCase("Ничего не найдено.", PairVerdict.NotFound)]
    [TestCase("Ничего не найдено.[1][3]", PairVerdict.NotFound)]
    [TestCase("**Нет**, взаимодействий не выявлено.", PairVerdict.NotFound)]
    
    // не найдено, но описан серьёзный риск -> не чистый результат
    [TestCase("**Не найдено**, но возможны **кровотечения**.", PairVerdict.Unclear)]
    [TestCase("**Взаимодействие не найдено.** Описаны **судороги** и **серотониновый синдром**.", PairVerdict.Unclear)]
    [TestCase("Ничего не найдено. Описаны судороги при передозировке.", PairVerdict.Unclear)]
    
    // неясно
    [TestCase("**Нет однозначного ответа** на этот вопрос.", PairVerdict.Unclear)]
    [TestCase("**Нет однозначного ответа**. Линезолид нельзя сочетать с ИОЗС.", PairVerdict.Unclear)]
    [TestCase("Не удалось получить надёжный ответ.", PairVerdict.Unclear)]
    [TestCase("Нет данных о взаимодействии.", PairVerdict.Unclear)]
    [TestCase("Нет информации о взаимодействии.", PairVerdict.Unclear)]
    [TestCase("Просто текст без формы.", PairVerdict.Unclear)]
    public void Verdict_from_answer_text(string raw, PairVerdict expected)
    {
        var (verdict, _) = SearchAnswerParser.Classify(raw);
        verdict.Should().Be(expected);
    }

    [TestCase("Не противопоказано при указанных дозах.")]
    [TestCase("**Не противопоказано** одновременное применение.")]
    public void Not_contraindicated_is_not_read_as_contraindicated(string raw)
    {
        var (verdict, _) = SearchAnswerParser.Classify(raw);
        verdict.Should().NotBe(PairVerdict.Contraindicated);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Empty_answer_is_Unclear(string? raw)
    {
        var (verdict, _) = SearchAnswerParser.Classify(raw);
        verdict.Should().Be(PairVerdict.Unclear);
    }

    [Test]
    public void Summary_drops_citations_markup_and_disclaimer()
    {
        var raw = "**Нет**, взаимодействий не найдено.[1][3] " +
                  "Перед приёмом препаратов проконсультироваться с врачом.";

        var (_, summary) = SearchAnswerParser.Classify(raw);

        summary.Should()
            .NotContain("[1]")
            .And.NotContain("**")
            .And.NotContain("проконсультироваться")
            .And.Contain("взаимодействий не найдено");
    }

    [Test]
    public void Summary_is_truncated()
    {
        var raw = "**Да**, " + new string('о', 1000) + ".";

        var (_, summary) = SearchAnswerParser.Classify(raw);

        summary.Length.Should().BeLessThanOrEqualTo(401);
    }
}