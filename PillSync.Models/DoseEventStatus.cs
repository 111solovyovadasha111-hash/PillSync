namespace PillSync.Models;

/// <summary>
/// Статус события приема препарата.
/// </summary>
public enum DoseEventStatus
{
    /// <summary>Ожидается (не отмечен).</summary>
    Pending,

    /// <summary>Принят.</summary>
    Taken,

    /// <summary>Пропущен (если просрочили отметку).</summary>
    Missed
}