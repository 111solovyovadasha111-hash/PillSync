namespace PillSync.DTO;

/// <summary>
/// DTO для отображения события приема препарата.
/// </summary>
public class DoseEventDto
{
    /// <summary>Уникальный идентификатор события.</summary>
    public int Id { get; set; }

    /// <summary>Запланированное время приема (UTC).</summary>
    public DateTime ScheduledAt { get; set; }

    /// <summary>Статус приема (Pending, Taken, Missed, Overdue).</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Название препарата.</summary>
    public string MedicationName { get; set; } = string.Empty;

    /// <summary>Дозировка препарата.</summary>
    public string Dose { get; set; } = string.Empty;
}