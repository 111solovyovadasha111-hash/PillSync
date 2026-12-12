
using System.Text.RegularExpressions;

namespace PillSync.Ai;


/// <summary>
/// перевод SearchAPI в вердикт о взаимодействии препаратов
/// </summary>
public static class SearchAnswerParser
{
    private static readonly Regex Bold = new(@"\*\*(.+?)\*\*", RegexOptions.Singleline);
    private static readonly Regex Citations = new(@"\[\d+\]");
    private static readonly Regex Disclaimer =
        new(@"Перед (приёмом|применением)[^.]*проконсультироваться с врачом\.?", RegexOptions.IgnoreCase);
    private static readonly Regex StartsYes = new(@"^да\b", RegexOptions.IgnoreCase);
    private static readonly Regex StartsNo = new(@"^нет\b", RegexOptions.IgnoreCase);

    private static readonly string[] Unsure =
     ["нет однозначного", "не удалось", "ничего не нашлось", "нет данных", "нет информации", "недостаточно"];
    private static readonly string[] Serious =
        ["серотонинов", "рабдомиолиз", "кровотеч", "блокад", "qt", "угнетение дыхания",
         "коллапс", "судорог", "летальн", "угрожающ", "осторожн", "контроль", "нельзя", "нежелательн", "не рекомендуется"];

    /// <summary>
    /// "противопоказан" самое сильное условие ("не противопоказано" не считается)
    /// </summary>
    private static readonly Regex ContraindicatedRx = new(
    @"(?<!\bне\s)(?<!\bнет\s)\bпротивопоказан(?!и)\p{L}*",
    RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static (PairVerdict Verdict, string Summary) Classify(string? raw)
    {
        var text = Citations.Replace(raw ?? "", "");
        var bold = Bold.Matches(text).Select(m => m.Groups[1].Value.Trim().ToLowerInvariant());
        var plain = Disclaimer.Replace(text.Replace("**", ""), "").Trim();
        var summary = Summarize(plain);

        var headlines = bold.Append(FirstSentence(plain).ToLowerInvariant()).ToList();

        // противопоказание
        if (ContraindicatedRx.IsMatch(plain))
            return (PairVerdict.Contraindicated, summary);

        // неопределённость
        if (headlines.Any(b => Unsure.Any(b.Contains)))
            return (PairVerdict.Unclear, summary);

        // не найдено или нет
        if (headlines.Any(b => b.Contains("не найден") || StartsNo.IsMatch(b)))
        {
            var low = plain.ToLowerInvariant();
            return (Serious.Any(low.Contains) ? PairVerdict.Unclear : PairVerdict.NotFound, summary);
        }

        // да — найдено взаимодействие, но без противопоказания
        if (headlines.Any(b => StartsYes.IsMatch(b)))
            return (PairVerdict.Caution, summary);

        return (PairVerdict.Unclear, summary);
    }

    /// <summary>
    /// первое предложение для вердикта
    /// </summary>
    private static string FirstSentence(string plain)
    {
        var s = plain.Trim();
        var end = s.IndexOfAny(new[] { '.', '!', '?', '\n' });
        return (end < 0 ? s : s[..end]).Trim();
    }

    /// <summary>
    /// итоговый текст для пользователя
    /// </summary>
    private static string Summarize(string plain)
    {
        var s = Disclaimer.Replace(plain, "");
        s = Regex.Replace(s, @"[\*\u2022]\s*", " ");
        s = Regex.Replace(s, @"\s+", " ").Trim();
        return s.Length <= 400 ? s : s[..400].TrimEnd() + "…";
    }
}