using System.Text.RegularExpressions;

namespace PillSync.Api.Ai;

internal static class ProductMatch
{
    private static readonly Dictionary<string, string[]> Groups = new()
    {
        ["алкоголь"] = ["алкого", "этанол", "спирт", "пив", "вин", "водк"],
    };

    // true, если текст говорит именно о продукте
    public static bool SentenceMentionsProduct(string text, string product)
    {
        var s = Normalize(text);
        var p = Normalize(product);

        if (Groups.TryGetValue(p, out var group))
            return group.Any(stem => HasWordStart(s, stem));

        // Составной продукт: каждое слово должно встретиться, например «апельсиновый сок».
        var words = p.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 0 && words.All(w => HasWordStart(s, Stem(w)));
    }

    // основа слова: без двух последних букв, но не короче трёх символов.
    internal static string Stem(string word)
    {
        var w = Normalize(word);
        return w.Length <= 3 ? w : w[..Math.Max(3, w.Length - 2)];
    }

    // основа должна начинаться с начала слова.
    private static bool HasWordStart(string text, string stem) =>
        Regex.IsMatch(text, @"(?<!\p{L})" + Regex.Escape(stem));

    private static string Normalize(string s) =>
        s.Trim().ToLowerInvariant().Replace('ё', 'е');
}