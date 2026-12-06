
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;

public interface IProductCheckService
{
    Task<ProductCheckResult> CheckAsync(string product, IReadOnlyList<MedicationInput> meds,
        CancellationToken ct = default);
}