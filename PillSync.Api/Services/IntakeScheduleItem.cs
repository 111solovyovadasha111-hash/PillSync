namespace PillSync.Api.Services;

/// <summary>
/// Элемент расписания приема препарата.
/// </summary>
/// <param name="Medication">Название препарата.</param>
/// <param name="TimeOfDay">Время приема в формате "ЧЧ:ММ".</param>
/// <param name="Instruction">Инструкция по приему (например, "после еды").</param>
public record IntakeScheduleItem(
    string Medication,
    string TimeOfDay,
    string Instruction);