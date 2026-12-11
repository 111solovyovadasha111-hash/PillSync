using PillSync.Api.Models;

namespace PillSync.Api.Ai.Meals;
public record MealFact(MealRelation Relation, int OffsetMinutes, string? SourceUrl);