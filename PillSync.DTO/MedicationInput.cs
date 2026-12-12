using PillSync.Models;

namespace PillSync.DTO;

/// <summary>
/// Входные данные о препарате для ИИ-сервисов.
/// </summary>
/// <param name="Name">Название препарата.</param>
/// <param name="ActiveIngredient">Действующее вещество.</param>
/// <param name="Dose">Дозировка.</param>
/// <param name="DoseUnit">Единица измерения.</param>
/// <param name="Intake">Настройки приема.</param>
/// <param name="ReleaseForm">Форма выпуска.</param>
public record MedicationInput(
    string Name,
    string ActiveIngredient,
    string Dose,
    string DoseUnit,
    IntakeSettings? Intake,
    ReleaseFormKind ReleaseForm = ReleaseFormKind.Unknown
);