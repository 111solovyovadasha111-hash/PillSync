using PillSync.Models;
using PillSync.DTO;

namespace PillSync.Api.Services;

/// <summary>
/// Сервис для управления препаратами пользователя (CRUD).
/// </summary>
public interface IMedicationService
{
    /// <summary>
    /// Возвращает список всех препаратов, принадлежащих пользователю.
    /// </summary>
    /// <returns>Список препаратов пользователя.</returns>
    Task<List<Medication>> GetAllForUserAsync(string userId);

    /// <summary>
    /// Создает новый препарат для пользователя и генерирует события приема.
    /// </summary>
    /// <returns>Созданный препарат.</returns>
    Task<Medication> CreateAsync(string userId, MedicationCreateDto dto);

    /// <summary>
    /// Обновляет существующий препарат.
    /// </summary>
    /// <returns>true, если препарат найден и обновлен; иначе false.</returns>
    Task<bool> UpdateAsync(string userId, int id, MedicationUpdateDto dto);

    /// <summary>
    /// Удаляет препарат пользователя.
    /// </summary>
    /// <returns>true, если препарат найден и удален; иначе false.</returns>
    Task<bool> DeleteAsync(string userId, int id);
}