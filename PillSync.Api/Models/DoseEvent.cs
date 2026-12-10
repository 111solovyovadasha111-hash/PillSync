namespace PillSync.Api.Models;

public class DoseEvent
{
    public int Id { get; set; } // Уникальный номер самого приема как события
    
    public string UserId { get; set; } = string.Empty; // Владелец (для изоляции данных)
    
    public int MedicationId { get; set; }
    public Medication? Medication { get; set; } // Навигационное свойство

    public DateTime ScheduledAt { get; set; } // Время, когда нужно выпить (UTC)
    
    public DoseEventStatus Status { get; set; } = DoseEventStatus.Pending;
    
    public DateTime? MarkedAt { get; set; } // Время, когда нажали "Принять" (UTC)
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Для метрики "создано <= 5 мин"
}

public enum DoseEventStatus
{
    Pending, // Ожидается (не отмечен)
    Taken,   // Принят
    Missed   // Пропущен (если просрочили)
}