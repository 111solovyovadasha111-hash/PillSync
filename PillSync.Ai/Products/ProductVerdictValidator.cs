using PillSync.Models;
using System.Text.RegularExpressions;

namespace PillSync.Ai;

/// <summary>
///  Проверка ответа модели по продукту (без логов)
/// </summary>
internal static class ProductVerdictValidator
{
    // разрешено не может сопровождаться запретом в цитате
    private static readonly Regex Prohibition = new(
        @"нельзя|запрещ|противопоказ|не рекомендуется|избегать|исключить|не следует|не допускается",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static ProductVerdictCheck Validate(
        string? json, string sourceText, string? source, string ingredient, string product)
    {
        using var doc = AiJson.ReadObject(json, out var readReason);
        if (doc is null)
            return Reject(readReason ?? "parse");

        var root = doc.RootElement;
        var verdictText = AiJson.GetString(root, "verdict");
        var evidence = (AiJson.GetString(root, "evidence") ?? "").Trim();

        if (!Enum.TryParse<ProductVerdict>(verdictText, out var verdict) || !Enum.IsDefined(verdict))
            return Reject("verdict");

        if (verdict == ProductVerdict.Unknown)
            return Reject("model-unknown");

        var sourceReason = SourceCheck.Check(evidence, sourceText, source, ingredient);
        if (sourceReason is not null)
            return Reject(sourceReason);

        if (!ProductMatch.SentenceMentionsProduct(evidence, product))
            return Reject("product-not-in-evidence");

        if (verdict == ProductVerdict.Allowed && Prohibition.IsMatch(evidence))
            return Reject("allowed-with-prohibition");

        return new ProductVerdictCheck(verdict, evidence, null);
    }

    private static ProductVerdictCheck Reject(string code) =>
        new(ProductVerdict.Unknown, null, code);
}