namespace PillSync.Models;

/// <summary>
/// Препарат, назначенный пользователю.
/// </summary>
public class Medication
{
    /// <summary>Уникальный идентификатор препарата.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор пользователя-владельца.</summary>
    public string? UserId { get; set; }

    /// <summary>Название препарата.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Действующее вещество.</summary>
    public string ActiveIngredient { get; set; } = string.Empty;

    /// <summary>Дозировка.</summary>
    public string Dose { get; set; } = string.Empty;

    /// <summary>Единица измерения.</summary>
    public string DoseUnit { get; set; } = string.Empty;

    /// <summary>Дата начала приема.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Дата окончания приема (необязательно).</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Частота приема.</summary>
    public FrequencyKind Frequency { get; set; } = FrequencyKind.Daily;

    /// <summary>Интервал для приема "каждые N дней".</summary>
    public int Interval { get; set; } = 1;

    /// <summary>Количество приемов в день.</summary>
    public int DosesPerDay { get; set; } = 1;

    /// <summary>Отношение к еде.</summary>
    public MealRelation MealRelation { get; set; } = MealRelation.Unknown;

    /// <summary>Смещение в минутах относительно еды.</summary>
    public int MealOffsetMinutes { get; set; }

    /// <summary>Список времени приема в течение дня.</summary>
    public List<TimeOnly> IntakeTimes { get; set; } = new();

    /// <summary>Форма выпуска.</summary>
    public ReleaseFormKind ReleaseForm { get; set; } = ReleaseFormKind.Unknown;
}