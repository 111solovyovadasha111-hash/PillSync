namespace PillSync.Models;

public enum DoseEventStatus
{
    Pending, // Ожидается (не отмечен)
    Taken,   // Принят
    Missed   // Пропущен (если просрочили)
}