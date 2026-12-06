using PillSync.Api.Models;
using System.Text.Json.Serialization;

namespace PillSync.Api.Ai.Dto;

public record IntakeSettings( // как принимается препарат относительно еды
    FrequencyKind Frequency,
    int Interval, // X для «каждые X дней/недель/месяцев», иначе 1
    int DosesPerDay,  // 1–3, 4 = «более 3»
    MealRelation Meal,
    int OffsetMinutes = 0)
{
    public static IntakeSettings Default => new(FrequencyKind.Daily, 1, 1, MealRelation.Unknown);
}

public record MedicationInput(
    string Name,
    string? ActiveIngredient,
    string? Dose,
    string? DoseUnit,
    IntakeSettings? Intake = null,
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

public record IntakeScheduleItem(
    string Medication,
    string TimeOfDay,      // "08:00"
    string Instruction);   // "после еды"

//public record InteractionCheckResult(
//    IReadOnlyList<DrugInteraction> Interactions,
//    IReadOnlyList<IntakeScheduleItem> Schedule)
//{
//    public const string DisclaimerText =
//        "Информация носит справочный характер и не является медицинской рекомендацией. Проконсультируйтесь с врачом.";

//    public string Disclaimer { get; init; } = DisclaimerText;
//    public CheckStatus Status { get; init; } = CheckStatus.Completed;
//    public string? Message { get; init; }

//    public static InteractionCheckResult Insufficient(string? message = null) => new([], [])
//    {
//        Status = CheckStatus.InsufficientData,
//        Message = message ??
//            "Недостаточно данных для оценки совместимости. Проконсультируйтесь с врачом или фармацевтом."
//    };
//}
public record MedicationIntakeInfo(
    int MedicationId,
    string Name,
    MealRelation MealRelation,
    int OffsetMinutes,
    string? SourceUrl,
    bool FromUser,
    string Recommendation);

public record MedicationsIntakeResponse(
    IReadOnlyList<MedicationIntakeInfo> Medications);
public record InteractionsResponse(
    CheckStatus Status,
    IReadOnlyList<DrugInteraction> Interactions,
    string? Message);

public record ProductCheckRequest(IReadOnlyList<int>? MedicationIds, string? Product);

public record ProductCheckResponse(
    ProductVerdict Verdict,                       // итог по всем препаратам
    string Product,
    IReadOnlyList<ProductFinding> Findings,       // вердикт по каждому препарату, с цитатой и ссылкой
    string Message);
