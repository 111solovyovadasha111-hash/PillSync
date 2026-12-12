using System.Text.RegularExpressions;
namespace PillSync.Ai;

 public static class ProductMatch
{
    private static readonly Dictionary<string, string[]> Groups = new()
    {
        ["алкоголь"] = ["алкого", "этанол", "спирт", "пив", "вин", "водк"],
    };

    /// <summary>
    /// true, если текст говорит именно о продукте
    /// </summary>

    public static bool SentenceMentionsProduct(string text, string product)
    {
        var s = TextMatch.Normalize(text);
        var p = TextMatch.Normalize(product);

        if (Groups.TryGetValue(p, out var group))
            return group.Any(stem => HasWordStart(s, stem));

        // Составной продукт: каждое слово должно встретиться, например «апельсиновый сок».
        var words = p.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 0 && words.All(w => HasWordStart(s, Stem(w)));
    }

    /// <summary>
    ///  без двух последних букв, но не короче трёх символов
    /// </summary>
 
    public static string Stem(string word)
    {
        var w = TextMatch.Normalize(word);
        return w.Length <= 3 ? w : w[..Math.Max(3, w.Length - 2)];
    }

    /// <summary>
    /// основа должна начинаться с начала слова
    /// </summary>
    private static bool HasWordStart(string text, string stem) =>
        Regex.IsMatch(text, @"(?<!\p{L})" + Regex.Escape(stem));
}