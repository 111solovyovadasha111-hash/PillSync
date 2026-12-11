using PillSync.Api.Ai.Products;
using PillSync.Api.Models;
using System.Text.Json.Serialization;

namespace PillSync.Api.Ai.Dto;


public record MedicationInput(
    string Name,
    string? ActiveIngredient,
    ReleaseFormKind ReleaseForm = ReleaseFormKind.Unknown);

public record DrugInteraction(
    string DrugA, string DrugB, InteractionSeverity Severity,
    string Description, string Recommendation, string? Source = null);

// сервер берет userId из JWT
public record InteractionCheckRequest(IReadOnlyList<MedicationInput> Medications);
public record InteractionCheckByIdsRequest(IReadOnlyList<int> MedicationIds);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InteractionSeverity {
    None,
    Minor,
    Moderate,
    Major
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CheckStatus {
    Completed,
    InsufficientData
}

public record MedicationIntakeInfo(
    int MedicationId,
    string Name,
    MealRelation MealRelation,
    int OffsetMinutes,
    string? SourceUrl,
    bool FromUser,
    string Recommendation);

public record MedicationsIntakeResponse(IReadOnlyList<MedicationIntakeInfo> Medications)
{
    public string Disclaimer => AiTexts.Disclaimer;
}
public record InteractionsResponse(
    CheckStatus Status,
    IReadOnlyList<DrugInteraction> Interactions,
    string? Message)
{
    public string Disclaimer => AiTexts.Disclaimer;
}

public record ProductCheckRequest(IReadOnlyList<int>? MedicationIds, string? Product);

public record ProductCheckResponse(
    ProductVerdict Verdict,
    string Product,
    IReadOnlyList<ProductFinding> Findings,
    string Message)
{
    public string Disclaimer => AiTexts.Disclaimer;
}