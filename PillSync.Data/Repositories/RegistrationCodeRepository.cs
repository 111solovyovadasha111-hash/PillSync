using Microsoft.EntityFrameworkCore;
using PillSync.Models;

namespace PillSync.Data.Repositories;

public sealed class RegistrationCodeRepository : IRegistrationCodeRepository
{
    private readonly AppDbContext _db;

    public RegistrationCodeRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<RegistrationCode?> GetLatestByNormalizedEmailAsync(
        string normalizedEmail,
        CancellationToken ct = default)
    {
        EnsureNormalizedEmail(normalizedEmail);

        return _db.RegistrationCodeChallenges
            .AsNoTracking()
            .Where(x => x.NormalizedEmail == normalizedEmail)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<RegistrationCode> AddAsync(
        RegistrationCode registrationCode,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(registrationCode);
        Validate(registrationCode);

        _db.RegistrationCodeChallenges.Add(registrationCode);
        await _db.SaveChangesAsync(ct);

        return registrationCode;
    }

    public async Task<bool> UpdateAsync(
        RegistrationCode registrationCode,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(registrationCode);
        Validate(registrationCode);

        var existing = await _db.RegistrationCodeChallenges
            .FirstOrDefaultAsync(x => x.Id == registrationCode.Id, ct);

        if (existing is null)
            return false;

        existing.CodeHash = registrationCode.CodeHash;
        existing.LastSentAtUtc = registrationCode.LastSentAtUtc;
        existing.ExpiresAtUtc = registrationCode.ExpiresAtUtc;
        existing.FailedAttempts = registrationCode.FailedAttempts;
        existing.IsUsed = registrationCode.IsUsed;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public Task<int> DeleteExpiredAsync(
        DateTime nowUtc,
        CancellationToken ct = default)
    {
        EnsureUtc(nowUtc, nameof(nowUtc));

        return _db.RegistrationCodeChallenges
            .Where(x => x.ExpiresAtUtc <= nowUtc)
            .ExecuteDeleteAsync(ct);
    }

    private static void Validate(RegistrationCode code)
    {
        EnsureNormalizedEmail(code.NormalizedEmail);

        if (string.IsNullOrWhiteSpace(code.CodeHash))
            throw new ArgumentException("Не задан хеш кода.", nameof(code));

        EnsureUtc(code.CreatedAtUtc, nameof(code.CreatedAtUtc));
        EnsureUtc(code.LastSentAtUtc, nameof(code.LastSentAtUtc));
        EnsureUtc(code.ExpiresAtUtc, nameof(code.ExpiresAtUtc));

        if (code.ExpiresAtUtc <= code.CreatedAtUtc)
            throw new ArgumentException(
                "Срок действия кода должен быть позже времени создания.",
                nameof(code));

        if (code.FailedAttempts < 0)
            throw new ArgumentOutOfRangeException(
                nameof(code.FailedAttempts),
                "Число неудачных попыток не может быть отрицательным.");
    }

    private static void EnsureNormalizedEmail(string normalizedEmail)
    {
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            throw new ArgumentException(
                "Не указан нормализованный email.",
                nameof(normalizedEmail));
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "Дата и время должны быть в UTC.",
                parameterName);
    }
}