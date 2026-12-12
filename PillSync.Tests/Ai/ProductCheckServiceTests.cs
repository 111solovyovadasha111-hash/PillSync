using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Ai.Products;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ProductCheckServiceTests
{
    private ISearchApiClient _search = null!;
    private ILlmCompletion _llm = null!;
    private IProductInteractionCache _cache = null!;
    private ProductCheckService _sut = null!;

    /// <summary>
    /// подключает заглушучные интерфейсы и иммитацию обращения к кэшу, который у нас пустой
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        _search = Substitute.For<ISearchApiClient>();
        _llm = Substitute.For<ILlmCompletion>();
        _cache = Substitute.For<IProductInteractionCache>();

        _cache.GetAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<ProductEvidence?>(null));
        _search.AskAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new SearchAnswer(null, null)));

        _sut = new ProductCheckService(_search, _llm, _cache,
            NullLogger<ProductCheckService>.Instance); 
    }

    [Test]
    public async Task Cache_hit_skips_search_and_model_and_uses_current_name()
    {
        _cache.GetAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<ProductEvidence?>(
                new ProductEvidence(ProductVerdict.Forbidden,
                    "Употребление алкоголя противопоказано", "https://medi.ru/x")));

        var result = await _sut.CheckAsync("алкоголь",
            new[] { TestData.Med("Новое название", "метронидазол") });

        result.Verdict
            .Should().Be(ProductVerdict.Forbidden);

        result.Findings
            .Should().ContainSingle()
            .Which.Medication.Should().Be("Новое название");

        _search.ReceivedCalls()
            .Should().BeEmpty();

        _llm.ReceivedCalls()
            .Should().BeEmpty();
    }

    [Test]
    public async Task Cache_key_ignores_case_and_spaces_in_product()
    {
        await _sut.CheckAsync("  АЛКОГОЛЬ  ",
            new[] { TestData.Med("Метронидазол-Акрихин", "метронидазол") });

        _cache.Received().GetAsync("метронидазол|Tablet|алкоголь",
            Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Empty_search_answer_gives_unknown_without_model()
    {
        _search.AskAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new SearchAnswer(null, "https://medi.ru/instrukciya/x/")));

        var result = await _sut.CheckAsync("молоко",
            new[] { TestData.Med("Препарат", "амоксициллин") });

        result.Verdict
            .Should().Be(ProductVerdict.Unknown);

        result.Findings
            .Should().ContainSingle()
            .Which.SourceUrl.Should().Be("https://medi.ru/instrukciya/x/");

        _llm.ReceivedCalls()
            .Should().BeEmpty();
    }

    [Test]
    public async Task Unknown_is_not_written_to_cache()
    {
        await _sut.CheckAsync("молоко",
            new[] { TestData.Med("Препарат", "амоксициллин") });

        _cache.ReceivedCalls()
            .Where(c => c.GetMethodInfo().Name == nameof(IProductInteractionCache.SetAsync))
            .Should().BeEmpty();
    }
}