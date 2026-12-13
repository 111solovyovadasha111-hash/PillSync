using FluentValidation;
using PillSync.Api.Services;
using PillSync.DTO;

namespace PillSync.Api.Handlers;

/// <summary>
/// Обработчик операций с профилем пользователя.
/// </summary>
public class ProfileHandler
{
    private readonly IProfileService _profileService;
    private readonly IValidator<UserProfileDto> _validator;

    public ProfileHandler(IProfileService profileService, IValidator<UserProfileDto> validator)
    {
        _profileService = profileService;
        _validator = validator;
    }

    /// <summary>
    /// Получить профиль пользователя.
    /// </summary>
    public async Task<UserProfileDto> GetProfileAsync(string userId)
    {
        return await _profileService.GetProfileAsync(userId);
    }

    /// <summary>
    /// Обновить профиль пользователя.
    /// </summary>
    public async Task<(bool Success, List<string>? Errors)> UpdateProfileAsync(string userId, UserProfileDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return (false, validationResult.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var success = await _profileService.UpdateProfileAsync(userId, dto);
        return (success, null);
    }
}