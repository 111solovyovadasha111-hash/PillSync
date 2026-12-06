using Microsoft.EntityFrameworkCore;
using PillSync.Api.Data;
using PillSync.Api.Models.Dtos;

namespace PillSync.Api.Services;

public class ProfileService : IProfileService
{
    private readonly AppDbContext _context;

    public ProfileService(AppDbContext context)
    {
        _context = context;
    }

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