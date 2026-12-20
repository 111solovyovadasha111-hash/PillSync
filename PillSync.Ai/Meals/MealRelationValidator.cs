using PillSync.Models;

namespace PillSync.Ai;

/// <summary>
/// Проверка ответа ии по правилу еды (без логов)
/// </summary>
internal static class MealRelationValidator
{
    public static MealValidation Validate(
        string? json, string sourceText, string? source, string ingredient, ReleaseFormKind form)
    {
        using var doc = AiJson.ReadObject(json, out var readReason);
        
        if (doc is null)
            return new(new MealFact(MealRelation.Unknown, 0, source), readReason ?? "parse");

        var root = doc.RootElement;
        var relText = AiJson.GetString(root, "relation");
        var evidence = (AiJson.GetString(root, "evidence") ?? "").Trim();
        string quote = evidence.Trim();
        var offset = root.TryGetProperty("offsetMinutes", out var off) && off.TryGetInt32(out var parsed)
            ? parsed
            : 0;

        if (!Enum.TryParse<MealRelation>(relText, out var relation) || !Enum.IsDefined(relation)
            || relation == MealRelation.Unknown)
            return Reject("relation", quote, source);
    

        var sourceReason = SourceCheck.Check(evidence, sourceText, source, ingredient);
        if (sourceReason is not null)
            return Reject(sourceReason, quote, source);

        if (!FormCheck.Confirmed(sourceText, form))
            return Reject("form-not-confirmed", quote, source);

        

        if (offset is < 0 or > 240)
            return Reject("offset", quote, source);

        if (relation == MealRelation.Independent && MealTextRules.MentionsMeal(evidence))
            return Reject("independent-with-meal", quote, source);

        if (!MealTextRules.RelationMatchesEvidence(relation, evidence))
            return Reject(MealTextRules.MealCategories(evidence).Count > 1 ? "mixed-relations" : "relation-mismatch", quote, source);

        if (MealTextRules.HasAlternativeOffsets(evidence))
            return Reject("alternative-offsets", quote, source);

        if (relation is not (MealRelation.BeforeMeal or MealRelation.AfterMeal))
            offset = 0;

        return new MealValidation(
        new MealFact(relation, offset, source, quote),
        null);
    }

    private static MealValidation Reject(string reason, string? quote, string? source) =>
      new(new MealFact(MealRelation.Unknown, 0, source, quote), reason);
}