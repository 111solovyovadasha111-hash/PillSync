using Microsoft.EntityFrameworkCore;
using PillSync.Data;
using PillSync.DTO;

namespace PillSync.Api.Services;

/// <summary>
/// Сервис для работы с профилем пользователя.
/// </summary>
public class ProfileService : IProfileService
{
    private readonly AppDbContext _context;

    public ProfileService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает профиль пользователя.
    /// </summary>
    /// <returns>DTO с данными профиля (или пустой DTO, если пользователь не найден).</returns>
    public async Task<UserProfileDto> GetProfileAsync(string userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return new UserProfileDto();

        return new UserProfileDto
        {
            FullName = user.FullName,
            Age = user.Age,
            Gender = user.Gender,
            Weight = user.Weight,
            ChronicDiseases = user.ChronicDiseases,
            RemindersEnabled = user.RemindersEnabled
        };
    }

    /// <summary>
    /// Обновляет профиль пользователя.
    /// </summary>
    /// <returns>true, если профиль найден и обновлен; иначе false.</returns>
    public async Task<bool> UpdateProfileAsync(string userId, UserProfileDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return false;

        user.FullName = dto.FullName;
        user.Age = dto.Age;
        user.Gender = dto.Gender;
        user.Weight = dto.Weight;
        user.ChronicDiseases = dto.ChronicDiseases;
        user.RemindersEnabled = dto.RemindersEnabled;

        await _context.SaveChangesAsync();
        return true;
    }
}