using PillSync.Models;

namespace PillSync.Ai;

// Проверка ответа модели по правилу еды. Без сети и логов: чистая функция.
internal static class MealRelationValidator
{
    public static MealValidation Validate(
        string? json, string sourceText, string? source, string ingredient, ReleaseFormKind form)
    {
        using var doc = AiJson.ReadObject(json, out var readReason);
        if (doc is null)
            return Reject(readReason ?? "parse");

        var root = doc.RootElement;
        var relText = AiJson.GetString(root, "relation");
        var evidence = (AiJson.GetString(root, "evidence") ?? "").Trim();
        var offset = root.TryGetProperty("offsetMinutes", out var off) && off.TryGetInt32(out var parsed)
            ? parsed
            : 0;

        if (!Enum.TryParse<MealRelation>(relText, out var relation) || !Enum.IsDefined(relation)
            || relation == MealRelation.Unknown)
            return Reject("relation");

        var sourceReason = SourceCheck.Check(evidence, sourceText, source, ingredient);
        if (sourceReason is not null)
            return Reject(sourceReason);

        if (!FormCheck.Confirmed(sourceText, form))
            return Reject("form-not-confirmed");

        if (offset is < 0 or > 240)
            return Reject("offset");

        if (relation == MealRelation.Independent && MealTextRules.MentionsMeal(evidence))
            return Reject("independent-with-meal");

        if (!MealTextRules.RelationMatchesEvidence(relation, evidence))
            return Reject(MealTextRules.MealCategories(evidence).Count > 1 ? "mixed-relations" : "relation-mismatch");

        if (MealTextRules.HasAlternativeOffsets(evidence))
            return Reject("alternative-offsets");

        // смещение имеет смысл только для «до» и «после» еды
        if (relation is not (MealRelation.BeforeMeal or MealRelation.AfterMeal))
            offset = 0;

        return new MealValidation(new MealFact(relation, offset, source), null);
    }

    private static MealValidation Reject(string code) =>
        new(new MealFact(MealRelation.Unknown, 0, null), code);
}