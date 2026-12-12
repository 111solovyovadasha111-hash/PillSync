namespace PillSync.Ai;

/// <summary>
/// проверка того, что ии опирается на текст поиска: цитата дословная, вещество подтверждено
/// </summary>
internal static class SourceCheck
{
    /// <summary>
    /// null — проверка пройдена, else код причины
    /// </summary>
    public static string? Check(string? evidence, string sourceText, string? source, string ingredient)
    {
        if (!IsVerbatim(evidence, sourceText))
            return "evidence";

        if (!TextMatch.IdentityConfirmed(sourceText, source, ingredient))
            return "identity";

        return null;
    }

    /// <summary>
    /// цитата дословно встречается в тексте
    /// </summary>
    public static bool IsVerbatim(string? evidence, string sourceText)
    {
        var e = evidence?.Trim() ?? "";
        return e.Length >= 5 &&
               TextMatch.Normalize(sourceText).Contains(TextMatch.Normalize(e), StringComparison.Ordinal);
    }
}