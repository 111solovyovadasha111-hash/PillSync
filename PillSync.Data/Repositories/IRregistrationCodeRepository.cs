using PillSync.Models;

namespace PillSync.Data.Repositories;

public interface IRegistrationCodeRepository
{
    Task<RegistrationCode?> GetLatestByNormalizedEmailAsync(
        string normalizedEmail,
        CancellationToken ct = default);

    Task<RegistrationCode> AddAsync(
        RegistrationCode registrationCode,
        CancellationToken ct = default);

    Task<bool> UpdateAsync(
        RegistrationCode registrationCode,
        CancellationToken ct = default);

    Task<int> DeleteExpiredAsync(
        DateTime nowUtc,
        CancellationToken ct = default);
}