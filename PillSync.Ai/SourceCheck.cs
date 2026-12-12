namespace PillSync.Ai;

// Ответ модели должен опираться на текст поиска: цитата дословная, вещество подтверждено.
internal static class SourceCheck
{
    // null — проверка пройдена, иначе код причины
    public static string? Check(string? evidence, string sourceText, string? source, string ingredient)
    {
        if (!IsVerbatim(evidence, sourceText))
            return "evidence";

        if (!TextMatch.IdentityConfirmed(sourceText, source, ingredient))
            return "identity";

        return null;
    }

    public static bool IsVerbatim(string? evidence, string sourceText)
    {
        var e = evidence?.Trim() ?? "";
        return e.Length >= 5 &&
               TextMatch.Normalize(sourceText).Contains(TextMatch.Normalize(e), StringComparison.Ordinal);
    }
}