using PillSync.Models;

namespace PillSync.Ai;
public record MealFact(MealRelation Relation, int OffsetMinutes, string? SourceUrl);