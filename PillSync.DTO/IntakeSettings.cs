using PillSync.Models;

namespace PillSync.DTO;

/// <summary>
/// Настройки приема препарата (частота, дозировка, отношение к еде).
/// </summary>
/// <param name="Frequency">Частота приема.</param>
/// <param name="Interval">Интервал для "каждые N дней/недель/месяцев".</param>
/// <param name="DosesPerDay">Количество приемов в день (от 1 до 4, где 4 = "более 3").</param>
/// <param name="Meal">Зависимость приема препарата от приемов пищи.</param>
/// <param name="OffsetMinutes">Смещение в минутах относительно приема пищи.</param>
public record IntakeSettings(
    FrequencyKind Frequency,
    int Interval,
    int DosesPerDay,
    MealRelation Meal,
    int OffsetMinutes = 0)
{
    /// <summary>
    /// Настройки по умолчанию: ежедневно, 1 раз в день, зависимость от еды неизвестна.
    /// </summary>
    public static IntakeSettings Default => new(FrequencyKind.Daily, 1, 1, MealRelation.Unknown);
}