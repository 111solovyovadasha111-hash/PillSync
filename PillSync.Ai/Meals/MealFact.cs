using PillSync.Models;

namespace PillSync.Ai.Meals;
public record MealFact(MealRelation Relation, int OffsetMinutes, string? SourceUrl);