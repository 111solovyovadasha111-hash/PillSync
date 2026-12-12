using System.Text.RegularExpressions;

namespace PillSync.Ai;

public static class ProductInputRules
{
    private static readonly Regex Pattern =
        new(@"^[\p{L}\p{N} \-,.()]{2,100}\z", RegexOptions.Compiled);

    /// <summary>
    /// Возвращает продукт без пробелов по краям или null, если формат неверный.
    /// </summary>
    public static string? Normalize(string? raw)
    {
        var trimmed = raw?.Trim();
        return trimmed is not null && Pattern.IsMatch(trimmed) ? trimmed : null;
    }
}