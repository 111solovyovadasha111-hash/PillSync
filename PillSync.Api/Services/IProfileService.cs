using PillSync.DTO;

namespace PillSync.Api.Services;

/// <summary>
/// Сервис для работы с профилем пользователя.
/// </summary>
public interface IProfileService
{
    /// <summary>
    /// Возвращает профиль пользователя.
    /// </summary>
    /// <returns>DTO с данными профиля.</returns>
    Task<UserProfileDto> GetProfileAsync(string userId);

    /// <summary>
    /// Обновляет профиль пользователя.
    /// </summary>
    /// <returns>true, если профиль найден и обновлен; иначе false.</returns>
    Task<bool> UpdateProfileAsync(string userId, UserProfileDto dto);
}