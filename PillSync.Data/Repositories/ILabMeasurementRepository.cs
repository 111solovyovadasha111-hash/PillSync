using PillSync.Models;

namespace PillSync.Data.Repositories;

public interface ILabMeasurementRepository
{
    Task<LabMeasurement?> GetByIdAsync(
        string userId,
        int id,
        CancellationToken ct = default);

    Task<IReadOnlyList<LabMeasurement>> GetByAnalysisIdAsync(
        string userId,
        int analysisId,
        CancellationToken ct = default);

    Task<LabMeasurement> AddAsync(
        string userId,
        int analysisId,
        LabMeasurement measurement,
        CancellationToken ct = default);

    Task<bool> UpdateAsync(
        string userId,
        LabMeasurement measurement,
        CancellationToken ct = default);

    Task<bool> DeleteAsync(
        string userId,
        int id,
        CancellationToken ct = default);
}