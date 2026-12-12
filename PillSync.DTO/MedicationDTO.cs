using PillSync.Models;

namespace PillSync.DTO;

/// <summary>
/// DTO для создания нового препарата.
/// </summary>
public class MedicationCreateDto
{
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

    /// <summary>Список времени приема в течение дня.</summary>
    public List<TimeOnly> IntakeTimes { get; set; } = new();

    /// <summary>Форма выпуска.</summary>
    public ReleaseFormKind ReleaseForm { get; set; } = ReleaseFormKind.Unknown;

    /// <summary>Частота приема.</summary>
    public FrequencyKind Frequency { get; set; } = FrequencyKind.Daily;

    /// <summary>Интервал для приема.</summary>
    public int Interval { get; set; } = 1;

    /// <summary>Количество приемов в день.</summary>
    public int DosesPerDay { get; set; } = 1;
}

/// <summary>
/// DTO для обновления существующего препарата.
/// </summary>
public class MedicationUpdateDto
{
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

    /// <summary>Список времени приема в течение дня.</summary>
    public List<TimeOnly> IntakeTimes { get; set; } = new();

    /// <summary>Форма выпуска.</summary>
    public ReleaseFormKind ReleaseForm { get; set; } = ReleaseFormKind.Unknown;

    /// <summary>Частота приема.</summary>
    public FrequencyKind Frequency { get; set; } = FrequencyKind.Daily;

    /// <summary>Интервал для приема.</summary>
    public int Interval { get; set; } = 1;

    /// <summary>Количество приемов в день.</summary>
    public int DosesPerDay { get; set; } = 1;
}