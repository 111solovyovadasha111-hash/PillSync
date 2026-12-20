using PillSync.Models;

namespace PillSync.Ai;
public sealed record MealFact(
    MealRelation Relation,
    int OffsetMinutes,
    string? SourceUrl,
    string? Evidence = null);