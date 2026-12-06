using PillSync.Api.Models.Dtos;

namespace PillSync.Api.Services;

public interface IProfileService
{
    Task<UserProfileDto> GetProfileAsync(string userId);
    Task<bool> UpdateProfileAsync(string userId, UserProfileDto dto);
}