using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace PillSync.Api.Ai;

// общие проверки текста ответов поиска: правило еды и проверка продуктов
public static class TextMatch
{
    private static readonly Dictionary<char, string> Translit = new()
    {
        ['а'] = "a",
        ['б'] = "b",
        ['в'] = "v",
        ['г'] = "g",
        ['д'] = "d",
        ['е'] = "e",
        ['ё'] = "e",
        ['ж'] = "zh",
        ['з'] = "z",
        ['и'] = "i",
        ['й'] = "y",
        ['к'] = "k",
        ['л'] = "l",
        ['м'] = "m",
        ['н'] = "n",
        ['о'] = "o",
        ['п'] = "p",
        ['р'] = "r",
        ['с'] = "s",
        ['т'] = "t",
        ['у'] = "u",
        ['ф'] = "f",
        ['х'] = "h",
        ['ц'] = "ts",
        ['ч'] = "ch",
        ['ш'] = "sh",
        ['щ'] = "sh",
        ['ы'] = "y",
        ['э'] = "e",
        ['ю'] = "yu",
        ['я'] = "ya",
        ['ь'] = "",
        ['ъ'] = ""
    };
    private static readonly Regex Spaces = new(@"\s+", RegexOptions.Compiled);
    private static readonly Regex Citation = new(@"\s*\[\d+\]", RegexOptions.Compiled);

    public static string Normalize(string? s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;

        var t = s.Replace("**", "")
                 .Replace("\u00AD", "") 
                 .Replace('\u00A0', ' ') 
                 .Replace('«', '"').Replace('»', '"')
                 .Replace('“', '"').Replace('”', '"').Replace('„', '"')
                 .Replace('’', '\'').Replace('‘', '\'');

        t = Citation.Replace(t, "");  // "приёма [1][3]." -> "приёма."
        t = t.ToLowerInvariant().Replace('ё', 'е');

        return Spaces.Replace(t, " ").Trim();
    }

    // основа названия для поиска первые 5 букв
    public static string Stem(string s)
    {
        var t = s.Trim().ToLowerInvariant();
        return t.Length > 5 ? t[..5] : t;
    }

    // личность подтверждена, если основа в тексте ответа или латинская основа в адресе инструкции
    public static bool IdentityConfirmed(string answerText, string? sourceUrl, string ingredient)
    {
        var word = FirstWord(ingredient);
        if (word.Length < 4) return false;

        var pattern = @"(?<!\p{L})" + Regex.Escape(word) + @"\p{L}*";
        if (Regex.IsMatch(Normalize(answerText), pattern)) return true;

        if (sourceUrl is null) return false;
        return sourceUrl.ToLowerInvariant().Contains(Transliterate(word), StringComparison.Ordinal);
    }
    private static string FirstWord(string ingredient)
    {
        var parts = Normalize(ingredient).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : "";
    }
    // перевод с руссского в латиницу
    private static string Transliterate(string ru) =>
    string.Concat(ru.Select(c => Translit.TryGetValue(c, out var l) ? l : c.ToString()));
}