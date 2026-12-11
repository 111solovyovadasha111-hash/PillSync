
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
namespace PillSync.Api.Ai;

public interface IProductCheckService
{
    Task<ProductCheckResult> CheckAsync(string product, IReadOnlyList<MedicationInput> meds,
        CancellationToken ct = default);
}