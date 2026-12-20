using PillSync.Models;

namespace PillSync.Ai;
public record MedicationIntakeInfo(
    int MedicationId,
    string Name,
    MealRelation MealRelation,
    int OffsetMinutes,
    string? SourceUrl,
    bool FromUser,
    string Recommendation,
    string? Evidence = null);
