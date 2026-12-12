namespace PillSync.Models;

/// <summary>
/// Событие приема препарата (конкретное напоминание).
/// </summary>
public class DoseEvent
{
    /// <summary>Уникальный идентификатор события.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор пользователя-владельца.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Идентификатор связанного препарата.</summary>
    public int MedicationId { get; set; }

    /// <summary>Навигационное свойство для связанного препарата.</summary>
    public Medication? Medication { get; set; }

    /// <summary>Запланированное время приема (UTC).</summary>
    public DateTime ScheduledAt { get; set; }

    /// <summary>Статус приема.</summary>
    public DoseEventStatus Status { get; set; } = DoseEventStatus.Pending;

    /// <summary>Время фактической отметки приема (UTC).</summary>
    public DateTime? MarkedAt { get; set; }

    /// <summary>Время создания события в системе (UTC).</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}