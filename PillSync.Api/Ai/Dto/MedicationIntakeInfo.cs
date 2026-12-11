using PillSync.Api.Models;

namespace PillSync.Api.Ai.Dto;
public record MedicationIntakeInfo(
    int MedicationId,
    string Name,
    MealRelation MealRelation,
    int OffsetMinutes,
    string? SourceUrl,
    bool FromUser,
    string Recommendation);
