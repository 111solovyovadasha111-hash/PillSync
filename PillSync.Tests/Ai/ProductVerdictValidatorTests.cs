using FluentAssertions;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Models;
using System.Text.Json;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ProductVerdictValidatorTests
{
    private const string Ingredient = "амоксициллин";
    private const string Url = "https://medi.ru/instrukciya/amoksitsillin_17653/";
    private const string Product = "молоко";

    private const string GoodText =
        "Амоксициллин принимают с молоком. Молоко можно пить во время приёма препарата.";
    private const string GoodEvidence = "Молоко можно пить во время приёма препарата.";

    /// <summary>
    /// JSON собирается сериализатором, чтобы кавычки в цитате экранировались как у модели
    /// </summary>
    private static string Json(string verdict, string evidence) =>
        JsonSerializer.Serialize(new { verdict, evidence });

    private static ProductVerdictCheck Run(
        string verdict, string evidence, string sourceText, string? source = Url) =>
        ProductVerdictValidator.Validate(Json(verdict, evidence), sourceText, source, Ingredient, Product);


    [Test]
    public void Allowed_without_prohibition_is_accepted()
    {
        var check = Run("Allowed", GoodEvidence, GoodText);

        check.Reason
            .Should().BeNull();
        check.Verdict
            .Should().Be(ProductVerdict.Allowed);
        check.Evidence
            .Should().Be(GoodEvidence);
    }

    [Test]
    public void Forbidden_with_contraindication_is_accepted()
    {
        // проверка запрета действует только для Allowed
        const string text = "Амоксициллин несовместим с молоком. " +
                            "Употребление молока противопоказано при приёме препарата.";
        const string evidence = "Употребление молока противопоказано при приёме препарата.";

        var check = Run("Forbidden", evidence, text);

        check.Reason
            .Should().BeNull();
        check.Verdict
            .Should().Be(ProductVerdict.Forbidden);
    }

    [Test]
    public void Limited_with_prohibition_wording_is_accepted()
    {
        const string evidence = "Молоко можно пить, но запивать им препарат нельзя.";
        var text = "Амоксициллин принимают с молоком. " + evidence;

        var check = Run("Limited", evidence, text);

        check.Reason
            .Should().BeNull();
        check.Verdict
            .Should().Be(ProductVerdict.Limited);
    }


    [Test]
    public void Allowed_with_prohibition_wording_is_rejected()
    {
        const string evidence = "Молоко можно пить, но запивать им препарат нельзя.";
        var text = "Амоксициллин принимают с молоком. " + evidence;

        var check = Run("Allowed", evidence, text);

        check.Reason
            .Should().Be("allowed-with-prohibition");
        check.Verdict
            .Should().Be(ProductVerdict.Unknown);
        check.Evidence
            .Should().BeNull();
    }

    [TestCase("Молоко можно пить, но запивать им препарат нельзя.")]
    [TestCase("Молоко можно пить, но это запрещено при приёме препарата.")]
    [TestCase("Молоко можно пить, но его не рекомендуется употреблять при приёме препарата.")]
    [TestCase("Молоко можно пить, но избегать его при приёме препарата.")]
    [TestCase("Молоко можно пить, но не следует пить его во время приёма препарата.")]
    [TestCase("Молоко можно пить, но это не допускается.")]
    [TestCase("Молоко можно пить, но сочетание противопоказано.")]
    public void Each_prohibition_word_blocks_allowed(string evidence)
    {
        var text = "Амоксициллин принимают с молоком. " + evidence;

        Run("Allowed", evidence, text).Reason
            .Should().Be("allowed-with-prohibition");
    }


    [Test]
    public void Product_mentioned_only_in_source_but_not_in_evidence_is_rejected()
    {
        // молоко есть в тексте инструкции, но не в цитате
        const string text = "Амоксициллин принимают натощак. Молоко при этом не влияет на всасывание.";
        const string evidence = "Амоксициллин принимают натощак.";

        var check = Run("Limited", evidence, text);

        check.Reason
            .Should().Be("product-not-in-evidence");
        check.Verdict
            .Should().Be(ProductVerdict.Unknown);
    }


    [Test]
    public void Model_unknown_is_rejected()
    {
        var check = Run("Unknown", GoodEvidence, GoodText);

        check.Reason
            .Should().Be("model-unknown");
    }

    [TestCase("Maybe")]
    [TestCase("allowed")] 
    [TestCase("")]
    public void Verdict_outside_enum_is_rejected(string verdict)
    {
        Run(verdict, GoodEvidence, GoodText).Reason
            .Should().Be("verdict");
    }

    [Test]
    public void Missing_verdict_field_is_rejected()
    {
        var raw = $"{{\"evidence\":\"{GoodEvidence}\"}}";

        ProductVerdictValidator.Validate(raw, GoodText, Url, Ingredient, Product)
            .Reason.Should().Be("verdict");
    }


    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Empty_model_answer_is_rejected(string? json)
    {
        ProductVerdictValidator.Validate(json, GoodText, Url, Ingredient, Product)
            .Reason.Should().Be("empty");
    }

    [Test]
    public void Answer_without_json_is_rejected()
    {
        ProductVerdictValidator.Validate("Молоко можно пить.", GoodText, Url, Ingredient, Product)
            .Reason.Should().Be("no-json");
    }


    [Test]
    public void Too_short_evidence_is_rejected()
    {
        Run("Allowed", "да", GoodText).Reason
            .Should().Be("evidence");
    }

    [Test]
    public void Inverted_paraphrase_is_rejected_as_evidence()
    {
        // ии переписала цитату
        const string text = "Амоксициллин принимают с молоком. Молоко нельзя пить во время приёма препарата.";

        Run("Allowed", GoodEvidence, text).Reason
            .Should().Be("evidence");
    }

    [Test]
    public void Text_about_other_drug_is_rejected_as_identity()
    {
        // ингредиента нет ни в тексте, ни в адресе источника
        const string text = "Молоко можно пить во время приёма препарата.";

        Run("Allowed", GoodEvidence, text, source: null)
            .Reason.Should().Be("identity");
    }

    [Test]
    public void Success_returns_trimmed_evidence_and_source_is_not_required_in_result()
    {
        var check = Run("Allowed", "  " + GoodEvidence + "  ", GoodText);

        check.Reason
            .Should().BeNull();
        check.Evidence
            .Should().Be(GoodEvidence);
    }
}