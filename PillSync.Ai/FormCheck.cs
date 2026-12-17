using PillSync.Models;
using System.Text.RegularExpressions;

namespace PillSync.Ai;

/// <summary>
/// проверяет, что текст относится к указанной форме
/// </summary>
internal static class FormCheck
{
    private static readonly Dictionary<ReleaseFormKind, Regex> OwnWords = new()
    {
        [ReleaseFormKind.Tablet] = new(@"таблет", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        [ReleaseFormKind.Injection] = new(@"инъекц|внутривен|внутримышеч|подкожн", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        [ReleaseFormKind.Solution] = new(@"раствор", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        [ReleaseFormKind.Drops] = new(@"капл", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        [ReleaseFormKind.Inhaler] = new(@"ингал", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        [ReleaseFormKind.Powder] = new(@"порош", RegexOptions.IgnoreCase | RegexOptions.Compiled),
        [ReleaseFormKind.Capsule] = new(@"капсул", RegexOptions.IgnoreCase | RegexOptions.Compiled),
    };

    private static readonly Regex OtherForms = new(
        @"капсул|таблет|раствор|инъекц|внутривен|внутримышеч|подкожн|капл|ингал|порош|суспенз|сироп|гел|мазь|свеч",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static bool Confirmed(string text, ReleaseFormKind form)
    {
        if (form == ReleaseFormKind.Unknown || !OwnWords.TryGetValue(form, out var own))
            return true;

        if (own.IsMatch(text))
            return true;

        // упоминается только другая форма — не подтверждаем
        return !OtherForms.IsMatch(text);
    }
}