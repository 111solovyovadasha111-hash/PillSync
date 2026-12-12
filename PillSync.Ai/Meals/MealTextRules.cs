using PillSync.Models;
using System.Text.RegularExpressions;

namespace PillSync.Ai;

/// <summary>
/// Правила, сопостовляющие цитату с вариантом времени приема
/// </summary>
internal static class MealTextRules
{
    private const string MealNoun = @"(?:еды|едой|еду|еде|при[её]м[аеуом]?\s+пищи)";

    private static readonly Regex MealMention = new(
        @"натощак|еда|еды|еде|еду|пищ|завтрак|обед|ужин",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex FastingRx = new(@"натощак", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex BeforeOrAfterRx = new(@"до или после", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex BeforeRx = new(@"(?:до|перед)\s+" + MealNoun, RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex DuringRx = new(@"(?<!не\s)во\s+время\s+" + MealNoun, RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex AfterRx = new(@"после\s+" + MealNoun, RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static bool MentionsMeal(string text) => MealMention.IsMatch(text);

    /// <summary>
    /// какие варианты времени назвала цитата (без учета натощак)
    /// </summary>
    public static HashSet<MealRelation> MealCategories(string evidence)
    {
        var core = FastingRx.Replace(evidence, " ");

        if (BeforeOrAfterRx.IsMatch(core))
            return [MealRelation.BeforeOrAfterMeal];

        var set = new HashSet<MealRelation>();
        if (BeforeRx.IsMatch(core)) set.Add(MealRelation.BeforeMeal);
        if (AfterRx.IsMatch(core)) set.Add(MealRelation.AfterMeal);
        if (DuringRx.IsMatch(core)) set.Add(MealRelation.WithMeal);
        return set;
    }

    public static bool RelationMatchesEvidence(MealRelation relation, string evidence) => relation switch
    {
        MealRelation.Fasting => FastingRx.IsMatch(evidence) && MealCategories(evidence).Count == 0,
        MealRelation.Independent => MealCategories(evidence).Count == 0,
        _ => MealCategories(evidence) is { Count: 1 } set && set.Contains(relation)
    };

    /// <summary>
    /// "через 1 час до или через 2–3 часа" — альтернативы с цифрами, сами не выбираем
    /// </summary>
    public static bool HasAlternativeOffsets(string evidence) =>
        Regex.IsMatch(evidence, @"\d") && evidence.Contains(" или ", StringComparison.OrdinalIgnoreCase);
}