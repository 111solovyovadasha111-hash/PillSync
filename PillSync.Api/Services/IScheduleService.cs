using PillSync.Models;

namespace PillSync.Api.Services;

/// <summary>
/// Сервис для генерации и управления расписанием приема препаратов.
/// </summary>
public interface IScheduleService
{
    /// <summary>
    /// Генерирует события приема для указанного препарата на заданное количество дней вперед.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task GenerateEventsForMedicationAsync(Medication medication, int daysAhead = 7);

    /// <summary>
    /// Удаляет все будущие (неотмеченные) события для препарата, чтобы пересоздать их с новым временем.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task ClearFutureEventsForMedicationAsync(int medicationId);
}